using AutoMapper;
using HireFlow.BLL.Repository.Storage;
using HireFlow.BLL.Repository.User;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Repository.Candidate
{
    public class CandidateProfileService : ICandidateProfileService
    {
        private readonly AppDbContext dbContext;
        private readonly IMapper mapper;
        private readonly IUserService userService;
        private readonly IFileStorageService fileStorageService;

        public CandidateProfileService(
            AppDbContext dbContext,
            IMapper mapper,
            IUserService userService,
            IFileStorageService fileStorageService)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
            this.userService = userService;
            this.fileStorageService = fileStorageService;
        }

        public CandidateProfileReadDTO? GetByUserId(string userId)
        {
            var user = this.userService.GetUserById(userId);
            if (user == null)
                return null;

            var data = this.dbContext.CandidateProfiles
                .Include(x => x.OtherLinks)
                .Include(x => x.Projects)
                .Include(x => x.Skills)
                .Include(x => x.Education)
                .Include(x => x.Certifications)
                .Include(x => x.Activities)
                .AsSplitQuery()
                .FirstOrDefault(x => x.UserId == userId);

            if (data == null)
            {
                return new CandidateProfileReadDTO
                {
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty
                };
            }

            var dto = this.mapper.Map<CandidateProfileReadDTO>(data);
            dto.FullName = user.FullName;
            dto.Email = user.Email ?? string.Empty;
            dto.SelectedSkillIds = data.Skills.Select(x => x.SkillId).ToList();

            return dto;
        }

        public void Create(string userId, CandidateProfileCreateDTO dto)
        {
            var user = this.userService.GetUserById(userId);
            if (user == null)
                return;

            var data = new CandidateProfile
            {
                UserId = userId,
                Phone = dto.Phone,
                BirthDate = dto.BirthDate,
                Address = dto.Address,
                ExperienceYears = dto.ExperienceYears,
                PortfolioUrl = dto.PortfolioUrl,
                LinkedInUrl = dto.LinkedInUrl,
                UpdatedAt = DateTime.UtcNow
            };

            foreach (var item in dto.OtherLinks)
            {
                data.OtherLinks.Add(this.mapper.Map<CandidateLink>(item));
            }

            foreach (var item in dto.Projects)
            {
                data.Projects.Add(this.mapper.Map<CandidateProject>(item));
            }

            foreach (var item in dto.Education)
            {
                data.Education.Add(this.mapper.Map<CandidateEducation>(item));
            }

            foreach (var item in dto.Certifications)
            {
                data.Certifications.Add(this.mapper.Map<CandidateCertification>(item));
            }

            foreach (var item in dto.Activities)
            {
                data.Activities.Add(this.mapper.Map<CandidateActivity>(item));
            }

            foreach (var skillId in dto.SelectedSkillIds)
            {
                data.Skills.Add(new CandidateSkill { SkillId = skillId });
            }

            user.FullName = dto.FullName;

            using var transaction = this.dbContext.Database.BeginTransaction();
            try
            {
                this.dbContext.CandidateProfiles.Add(data);
                this.dbContext.SaveChanges();

                var photoPath = this.fileStorageService.SaveFile(dto.ProfilePhoto, "ProfilePhoto", data.Id);
                if (string.IsNullOrEmpty(photoPath))
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Failed to save profile photo.");
                }

                data.ProfilePhotoPath = photoPath;
                this.dbContext.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                this.fileStorageService.DeleteCandidateFiles("ProfilePhoto", data.Id);
                transaction.Rollback();
                throw;
            }
        }

        public void Update(string userId, CandidateProfileUpdateDTO dto)
        {
            var user = this.userService.GetUserById(userId);
            if (user == null)
                return;

            var data = this.dbContext.CandidateProfiles
                .Include(x => x.OtherLinks)
                .Include(x => x.Projects)
                .Include(x => x.Skills)
                .Include(x => x.Education)
                .Include(x => x.Certifications)
                .Include(x => x.Activities)
                .AsSplitQuery()
                .FirstOrDefault(x => x.UserId == userId);

            if (data == null)
                return;

            data.Phone = dto.Phone;
            data.BirthDate = dto.BirthDate;
            data.Address = dto.Address;
            data.ExperienceYears = dto.ExperienceYears;
            data.PortfolioUrl = dto.PortfolioUrl;
            data.LinkedInUrl = dto.LinkedInUrl;

            data.OtherLinks.Clear();
            foreach (var item in dto.OtherLinks)
            {
                data.OtherLinks.Add(this.mapper.Map<CandidateLink>(item));
            }

            data.Projects.Clear();
            foreach (var item in dto.Projects)
            {
                data.Projects.Add(this.mapper.Map<CandidateProject>(item));
            }

            data.Education.Clear();
            foreach (var item in dto.Education)
            {
                data.Education.Add(this.mapper.Map<CandidateEducation>(item));
            }

            data.Certifications.Clear();
            foreach (var item in dto.Certifications)
            {
                data.Certifications.Add(this.mapper.Map<CandidateCertification>(item));
            }

            data.Activities.Clear();
            foreach (var item in dto.Activities)
            {
                data.Activities.Add(this.mapper.Map<CandidateActivity>(item));
            }

            data.Skills.RemoveAll(x => !dto.SelectedSkillIds.Contains(x.SkillId));
            foreach (var skillId in dto.SelectedSkillIds)
            {
                if (!data.Skills.Any(x => x.SkillId == skillId))
                    data.Skills.Add(new CandidateSkill { SkillId = skillId });
            }

            if (dto.ProfilePhoto != null)
            {
                var photoPath = this.fileStorageService.UpdateFile(dto.ProfilePhoto, "ProfilePhoto", data.Id);
                if (!string.IsNullOrEmpty(photoPath))
                {
                    data.ProfilePhotoPath = photoPath;
                }
            }

            // Reset so the candidate can generate one fresh AI summary after each profile update
            data.SummaryGeneratedAt = null;
            user.FullName = dto.FullName;
            data.UpdatedAt = DateTime.UtcNow;

            this.dbContext.SaveChanges();
        }

        public bool Exists(string userId)
        {
            var data = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (data == null)
                return false;

            return true;
        }
    }
}
