using AutoMapper;
using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Storage;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Repository.Application
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly IFileStorageService fileStorageService;
        private readonly INotificationService notificationService;

        public JobApplicationService(
            AppDbContext dbContext,
            IMapper mapper,
            IFileStorageService fileStorageService,
            INotificationService notificationService)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
            this.fileStorageService = fileStorageService;
            this.notificationService = notificationService;
        }

        public List<JobApplicationReadDTO> GetAllByUserId(string userId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return new List<JobApplicationReadDTO>();

            var data = this.dbContext.JobApplications
                .Where(x => x.CandidateProfileId == profile.Id)
                .OrderByDescending(x => x.UpdatedAt)
                .ToList();

            return this.mapper.Map<List<JobApplicationReadDTO>>(data);
        }

        public JobApplicationReadDTO? GetById(string userId, int applicationId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return null;

            var data = this.dbContext.JobApplications
                .FirstOrDefault(x => x.Id == applicationId && x.CandidateProfileId == profile.Id);

            if (data == null)
                return null;

            return this.mapper.Map<JobApplicationReadDTO>(data);
        }

        public JobApplicationReadDTO? GetOrInitForJob(string userId, int jobPostingId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return null;

            var data = this.dbContext.JobApplications
                .FirstOrDefault(x => x.JobPostingId == jobPostingId && x.CandidateProfileId == profile.Id);

            if (data == null)
            {
                return new JobApplicationReadDTO
                {
                    JobPostingId = jobPostingId,
                    CandidateProfileId = profile.Id,
                    SubmissionStatus = CandidateApplicationStatus.Incomplete
                };
            }

            return this.mapper.Map<JobApplicationReadDTO>(data);
        }

        public (bool Success, string? ErrorMessage, JobApplicationReadDTO? Data) SaveDraft(string userId, JobApplicationDraftDTO dto)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return (false, "Create your candidate profile before applying.", null);

            var data = this.dbContext.JobApplications
                .FirstOrDefault(x => x.JobPostingId == dto.JobPostingId && x.CandidateProfileId == profile.Id);

            if (data != null && (data.SubmissionStatus == CandidateApplicationStatus.Send || data.SubmissionStatus == CandidateApplicationStatus.Withdrawn))
                return (false, "This application can no longer be edited.", null);

            bool isNew = data == null;
            if (isNew)
            {
                data = new JobApplication
                {
                    JobPostingId = dto.JobPostingId,
                    CandidateProfileId = profile.Id
                };
            }

            data!.ApplicationStatement = dto.ApplicationStatement;
            data.SubmissionStatus = CandidateApplicationStatus.Draft;
            data.CurrentStage = null;
            data.AppliedAt = null;
            data.UpdatedAt = DateTime.UtcNow;

            if (isNew)
            {
                using var transaction = this.dbContext.Database.BeginTransaction();
                try
                {
                    this.dbContext.JobApplications.Add(data);
                    this.dbContext.SaveChanges();

                    if (dto.ResumeFile != null)
                    {
                        var resumePath = this.fileStorageService.SaveFile(dto.ResumeFile, "Resume", data.Id);
                        if (string.IsNullOrEmpty(resumePath))
                        {
                            transaction.Rollback();
                            return (false, "Failed to save CV file.", null);
                        }

                        data.ResumeFilePath = resumePath;
                        data.ResumeFileName = Path.GetFileName(resumePath);
                        this.dbContext.SaveChanges();
                    }

                    transaction.Commit();
                }
                catch
                {
                    this.fileStorageService.DeleteCandidateFiles("Resume", data.Id);
                    transaction.Rollback();
                    throw;
                }
            }
            else
            {
                if (dto.ResumeFile != null)
                {
                    var resumePath = this.fileStorageService.UpdateFile(dto.ResumeFile, "Resume", data.Id);
                    if (string.IsNullOrEmpty(resumePath))
                        return (false, "Failed to save CV file.", null);

                    data.ResumeFilePath = resumePath;
                    data.ResumeFileName = Path.GetFileName(resumePath);
                }

                this.dbContext.SaveChanges();
            }

            this.notificationService.Create(userId, $"Your draft application for Job #{dto.JobPostingId} has been saved.");

            return (true, null, this.mapper.Map<JobApplicationReadDTO>(data));
        }

        public (bool Success, string? ErrorMessage, JobApplicationReadDTO? Data) Send(string userId, JobApplicationSendDTO dto)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return (false, "Create your candidate profile before applying.", null);

            var data = this.dbContext.JobApplications
                .FirstOrDefault(x => x.JobPostingId == dto.JobPostingId && x.CandidateProfileId == profile.Id);

            if (data != null && (data.SubmissionStatus == CandidateApplicationStatus.Send || data.SubmissionStatus == CandidateApplicationStatus.Withdrawn))
                return (false, "This application has already been submitted or withdrawn.", null);

            bool hasSavedResume = data != null && !string.IsNullOrWhiteSpace(data.ResumeFilePath);
            if (dto.ResumeFile == null && !hasSavedResume)
                return (false, "Upload your CV (PDF) before sending your application.", null);

            bool isNew = data == null;
            if (isNew)
            {
                data = new JobApplication
                {
                    JobPostingId = dto.JobPostingId,
                    CandidateProfileId = profile.Id
                };
            }

            var now = DateTime.UtcNow;
            data!.ApplicationStatement = dto.ApplicationStatement;
            data.SubmissionStatus = CandidateApplicationStatus.Send;
            data.CurrentStage = ApplicationStage.Applied;
            data.AppliedAt = now;
            data.UpdatedAt = now;

            if (isNew)
            {
                using var transaction = this.dbContext.Database.BeginTransaction();
                try
                {
                    this.dbContext.JobApplications.Add(data);
                    this.dbContext.SaveChanges();

                    var resumePath = this.fileStorageService.SaveFile(dto.ResumeFile!, "Resume", data.Id);
                    if (string.IsNullOrEmpty(resumePath))
                    {
                        transaction.Rollback();
                        return (false, "Failed to save CV file.", null);
                    }

                    data.ResumeFilePath = resumePath;
                    data.ResumeFileName = Path.GetFileName(resumePath);
                    this.dbContext.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    this.fileStorageService.DeleteCandidateFiles("Resume", data.Id);
                    transaction.Rollback();
                    throw;
                }
            }
            else
            {
                if (dto.ResumeFile != null)
                {
                    var resumePath = this.fileStorageService.UpdateFile(dto.ResumeFile, "Resume", data.Id);
                    if (string.IsNullOrEmpty(resumePath))
                        return (false, "Failed to save CV file.", null);

                    data.ResumeFilePath = resumePath;
                    data.ResumeFileName = Path.GetFileName(resumePath);
                }

                this.dbContext.SaveChanges();
            }

            this.notificationService.Create(userId, $"Your application for Job #{dto.JobPostingId} has been submitted.");

            return (true, null, this.mapper.Map<JobApplicationReadDTO>(data));
        }

        public (bool Success, string? ErrorMessage) Withdraw(string userId, int applicationId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return (false, "Application not found.");

            var data = this.dbContext.JobApplications
                .FirstOrDefault(x => x.Id == applicationId && x.CandidateProfileId == profile.Id);

            if (data == null)
                return (false, "Application not found.");

            if (data.SubmissionStatus == CandidateApplicationStatus.Withdrawn)
                return (false, "Application is already withdrawn.");

            data.SubmissionStatus = CandidateApplicationStatus.Withdrawn;
            data.UpdatedAt = DateTime.UtcNow;
            this.dbContext.SaveChanges();

            this.notificationService.Create(userId, $"You withdrew your application for Job #{data.JobPostingId}.");

            return (true, null);
        }
    }
}
