using HireFlow.Common.DTOs;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Services;

public record AccountContact(string FullName, string? Email);

public class CandidateProfileService(AppDbContext context, ResumeStorage storage)
{
    public AccountContact? GetAccountContact(string userId) =>
        context.Users.Where(user => user.Id == userId).Select(user => new AccountContact(user.FullName, user.Email)).SingleOrDefault();

    public CandidateProfile? Find(string userId)
    {
        return context.CandidateProfiles
            .Include(profile => profile.Projects)
            .Include(profile => profile.Skills)
            .Include(profile => profile.Education)
            .Include(profile => profile.Certifications)
            .Include(profile => profile.Activities)
            .AsSplitQuery()
            .SingleOrDefault(profile => profile.UserId == userId);
    }

    public static CandidateProfileDTO ToDTO(CandidateProfile profile)
    {
        return new CandidateProfileDTO
        {
            Phone = profile.Phone,
            BirthDate = profile.BirthDate,
            Address = profile.Address,
            ExperienceYears = profile.ExperienceYears,
            ApplicationStatement = profile.ApplicationStatement,
            Projects = profile.Projects.Select(item => new CandidateProjectDTO
            {
                Name = item.Name,
                Description = item.Description,
            }).ToList(),
            Skills = profile.Skills.Select(item => new CandidateSkillDTO
            {
                SkillId = item.SkillId,
            }).ToList(),
            Education = profile.Education.Select(item => new CandidateEducationDTO
            {
                DegreeName = item.DegreeName,
                Institution = item.Institution,
                Result = item.Result,
                PassingYear = item.PassingYear,
                Duration = item.Duration,
            }).ToList(),
            Certifications = profile.Certifications.Select(item => new CandidateCertificationDTO
            {
                Name = item.Name,
                Provider = item.Provider,
                VerificationLink = item.VerificationLink,
            }).ToList(),
            Activities = profile.Activities.Select(item => new CandidateActivityDTO
            {
                Description = item.Description,
            }).ToList(),
        };
    }

    public async Task Save(CandidateProfile profile, CandidateProfileDTO dto, Stream? resume, string? filename)
    {
        if (dto.Skills.Select(skill => skill.SkillId).Distinct().Count() != dto.Skills.Count)
            throw new ArgumentException("Select each skill only once.");

        if (profile.Id == 0 && resume == null)
            throw new ArgumentException("Upload your CV.");

        string oldPath = profile.ResumeFilePath;
        string? newPath = null;
        if (resume != null)
        {
            newPath = await storage.Save(resume, filename);
            profile.ResumeFilePath = newPath;
            profile.ResumeFileName = Path.GetFileName(filename)!;
        }

        try
        {
            profile.Phone = dto.Phone;
            profile.BirthDate = dto.BirthDate;
            profile.Address = dto.Address;
            profile.ExperienceYears = dto.ExperienceYears;
            profile.ApplicationStatement = dto.ApplicationStatement;
            profile.Projects.Clear();
            foreach (var item in dto.Projects)
            {
                profile.Projects.Add(new CandidateProject
                {
                    Name = item.Name,
                    Description = item.Description,
                });
            }
            profile.Skills.RemoveAll(existing => !dto.Skills.Any(skill => skill.SkillId == existing.SkillId));
            foreach (var skill in dto.Skills)
            {
                if (!profile.Skills.Any(existing => existing.SkillId == skill.SkillId))
                    profile.Skills.Add(new CandidateSkill { SkillId = skill.SkillId });
            }
            profile.Education.Clear();
            foreach (var item in dto.Education)
            {
                profile.Education.Add(new CandidateEducation
                {
                    DegreeName = item.DegreeName,
                    Institution = item.Institution,
                    Result = item.Result,
                    PassingYear = item.PassingYear,
                    Duration = item.Duration,
                });
            }
            profile.Certifications.Clear();
            foreach (var item in dto.Certifications)
            {
                profile.Certifications.Add(new CandidateCertification
                {
                    Name = item.Name,
                    Provider = item.Provider,
                    VerificationLink = item.VerificationLink,
                });
            }
            profile.Activities.Clear();
            foreach (var item in dto.Activities)
            {
                profile.Activities.Add(new CandidateActivity
                {
                    Description = item.Description,
                });
            }
            profile.UpdatedAt = DateTime.UtcNow;
            if (profile.Id == 0)
                context.CandidateProfiles.Add(profile);
            await context.SaveChangesAsync();
        }
        catch
        {
            if (newPath != null) storage.Remove(newPath);
            throw;
        }
        if (newPath != null) storage.Remove(oldPath);
    }

    public async Task Delete(CandidateProfile profile)
    {
        context.CandidateProfiles.Remove(profile);
        await context.SaveChangesAsync();
        storage.Remove(profile.ResumeFilePath);
    }
}
