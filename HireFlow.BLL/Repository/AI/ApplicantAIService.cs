using HireFlow.BLL.Repository.Candidate;
using HireFlow.BLL.Repository.JobBoard;
using HireFlow.BLL.Repository.Storage;
using HireFlow.Common.Configuration;
using HireFlow.Common.DTOs;
using HireFlow.Common.Utilities;
using HireFlow.DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.AI
{
    public class ApplicantAIService : IApplicantAIService
    {
        private readonly AppDbContext dbContext;
        private readonly HttpClient httpClient;
        private readonly GeminiSettings geminiSettings;
        private readonly ICandidateProfileService candidateProfileService;
        private readonly IJobBoardService jobBoardService;
        private readonly IFileStorageService fileStorageService;

        public ApplicantAIService(
            AppDbContext dbContext,
            HttpClient httpClient,
            GeminiSettings geminiSettings,
            ICandidateProfileService candidateProfileService,
            IJobBoardService jobBoardService,
            IFileStorageService fileStorageService)
        {
            this.dbContext = dbContext;
            this.httpClient = httpClient;
            this.geminiSettings = geminiSettings;
            this.candidateProfileService = candidateProfileService;
            this.jobBoardService = jobBoardService;
            this.fileStorageService = fileStorageService;
        }

        public async Task<ProfileSummaryResultDTO> CreateProfileSummary(string userId, CandidateProfileFinalDTO profileDto)
        {
            var entity = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (entity == null)
            {
                return new ProfileSummaryResultDTO
                {
                    Success = false,
                    IsIncomplete = true,
                    Message = "Complete your profile to generate summary"
                };
            }

            if (!string.IsNullOrWhiteSpace(entity.ProfileSummary) && entity.SummaryGeneratedAt.HasValue)
            {
                return new ProfileSummaryResultDTO
                {
                    Success = true,
                    Summary = entity.ProfileSummary
                };
            }

            var allSkills = this.jobBoardService.GetSkills();
            var skillNames = new List<string>();
            foreach (var skillId in profileDto.SelectedSkillIds)
            {
                var found = allSkills.FirstOrDefault(s => s.Id == skillId);
                if (found != null)
                {
                    skillNames.Add(found.Name);
                }
            }

            var educationItems = new List<string>();
            foreach (var edu in profileDto.Education)
            {
                educationItems.Add($"{edu.DegreeName} at {edu.Institution}");
            }

            var projectItems = new List<string>();
            foreach (var project in profileDto.Projects)
            {
                projectItems.Add($"{project.Name}: {project.Description}");
            }

            var certItems = new List<string>();
            foreach (var cert in profileDto.Certifications)
            {
                certItems.Add(cert.Name);
            }

            var experienceText = profileDto.ExperienceYears == 0
                ? "Fresh Graduate (0 years)"
                : $"{profileDto.ExperienceYears} years";

            var prompt = $@"Write a one-line LinkedIn headline (the short line shown directly under a person's name on LinkedIn) for this job candidate.
Rules:
- Maximum 10 words strictly.
- Simple, natural tone.
- Does not need to be a grammatically complete sentence.
- Return ONLY the single headline line, with no quotes, no markdown, and no period at the end.

Candidate Data:
Experience: {experienceText}
Skills: {string.Join(", ", skillNames)}
Education: {string.Join("; ", educationItems)}
Projects: {string.Join("; ", projectItems)}
Certifications: {string.Join("; ", certItems)}";

            var rawText = await CallGeminiAsync(prompt, isJson: false);
            var cleaned = CleanHeadline(rawText, 10);

            entity.ProfileSummary = cleaned;
            entity.SummaryGeneratedAt = DateTime.UtcNow;
            this.dbContext.SaveChanges();

            return new ProfileSummaryResultDTO
            {
                Success = true,
                Summary = cleaned
            };
        }

        public async Task<(bool Success, string? ErrorMessage, SkillFitAnalysisReadDTO? Data)> CheckSkillFit(string userId, JobApplicationSendDTO dto)
        {
            var profile = this.candidateProfileService.GetByUserId(userId);
            if (profile == null || profile.Id == null)
                return (false, "Create and complete your candidate profile before analyzing fit.", null);

            var job = this.jobBoardService.GetById(dto.JobPostingId);
            if (job == null)
                return (false, "Job posting not found.", null);

            string cvText;
            if (dto.ResumeFile != null && dto.ResumeFile.Length > 0)
            {
                using var stream = dto.ResumeFile.OpenReadStream();
                cvText = CVTextExtractor.ExtractText(stream);
            }
            else
            {
                var existingApp = this.dbContext.JobApplications
                    .FirstOrDefault(x => x.JobPostingId == dto.JobPostingId && x.CandidateProfileId == profile.Id.Value);

                if (existingApp == null || string.IsNullOrWhiteSpace(existingApp.ResumeFilePath))
                    return (false, "Upload your CV (PDF) before analyzing fit.", null);

                var physicalPath = this.fileStorageService.GetPhysicalPath(existingApp.ResumeFilePath);
                cvText = CVTextExtractor.ExtractText(physicalPath);
            }

            if (string.IsNullOrWhiteSpace(cvText))
                return (false, "Could not read text from the uploaded CV PDF.", null);

            var allSkills = this.jobBoardService.GetSkills();
            var candidateSkills = new List<string>();
            foreach (var skillId in profile.SelectedSkillIds)
            {
                var found = allSkills.FirstOrDefault(s => s.Id == skillId);
                candidateSkills.Add(found != null ? found.Name : $"Skill #{skillId}");
            }

            var jobSkills = new List<string>();
            foreach (var reqSkill in job.RequiredSkills)
            {
                var kind = reqSkill.IsMandatory ? "Mandatory" : "Optional";
                jobSkills.Add($"{reqSkill.SkillName} ({kind})");
            }

            var educationItems = new List<string>();
            foreach (var edu in profile.Education)
            {
                educationItems.Add($"{edu.DegreeName} ({edu.Institution})");
            }

            var projectItems = new List<string>();
            foreach (var project in profile.Projects)
            {
                projectItems.Add($"{project.Name}: {project.Description}");
            }

            var certItems = new List<string>();
            foreach (var cert in profile.Certifications)
            {
                certItems.Add(cert.Name);
            }

            var prompt = $@"Compare this candidate against the job posting. Give separate, simple feedback for three sources:
1. Profile (candidate profile form data)
2. Cover Letter (application statement)
3. CV (extracted PDF text)

Rules:
- Use very simple, everyday words that are easy to understand.
- Keep every point short and concise (1 short sentence, max 14 words per point, 1 to 3 points per list).
- Do NOT elaborate and do NOT use complex words.
- Return ONLY valid JSON with this exact schema:
{{
  ""fitPercentage"": 0,
  ""profile"": {{
    ""goodFitPoints"": [""...""],
    ""gapPoints"": [""...""],
    ""improvementPoints"": [""...""]
  }},
  ""coverLetter"": {{
    ""goodFitPoints"": [""...""],
    ""gapPoints"": [""...""],
    ""improvementPoints"": [""...""]
  }},
  ""cv"": {{
    ""goodFitPoints"": [""...""],
    ""gapPoints"": [""...""],
    ""improvementPoints"": [""...""]
  }}
}}

JOB POSTING:
Title: {job.Title} ({job.DepartmentName}, {job.JobType})
Description: {job.Description}
Requirements: {job.Requirements}
Required Skills: {string.Join(", ", jobSkills)}

CANDIDATE PROFILE FORM:
Experience: {profile.ExperienceYears} years
Skills: {string.Join(", ", candidateSkills)}
Education: {string.Join("; ", educationItems)}
Projects: {string.Join("; ", projectItems)}
Certifications: {string.Join("; ", certItems)}

COVER LETTER (APPLICATION STATEMENT):
{dto.ApplicationStatement}

EXTRACTED CV TEXT:
{cvText}";

            var rawJson = await CallGeminiAsync(prompt, isJson: true);
            rawJson = StripCodeFences(rawJson);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<SkillFitAnalysisReadDTO>(rawJson, options);
            if (result == null)
                return (false, "Unable to parse AI fit analysis.", null);

            result.Profile ??= new SkillFitSectionDTO();
            result.CoverLetter ??= new SkillFitSectionDTO();
            result.Cv ??= new SkillFitSectionDTO();

            if (result.FitPercentage < 0) result.FitPercentage = 0;
            if (result.FitPercentage > 100) result.FitPercentage = 100;

            return (true, null, result);
        }

        private async Task<string> CallGeminiAsync(string prompt, bool isJson)
        {
            if (string.IsNullOrWhiteSpace(this.geminiSettings.ApiKey))
                throw new InvalidOperationException("Gemini API key is not configured in HireFlow.API user secrets.");

            var url = $"{this.geminiSettings.BaseUrl.TrimEnd('/')}/{this.geminiSettings.Model}:generateContent";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.4,
                    responseMimeType = isJson ? "application/json" : "text/plain"
                }
            };

            var jsonBody = JsonSerializer.Serialize(payload);
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("X-goog-api-key", this.geminiSettings.ApiKey);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using var response = await this.httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Gemini API error ({(int)response.StatusCode}): {responseBody}");
            }

            using var doc = JsonDocument.Parse(responseBody);
            var parts = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts");

            string outputText = string.Empty;
            foreach (var part in parts.EnumerateArray())
            {
                var isThought = part.TryGetProperty("thought", out var thoughtProp) && thoughtProp.GetBoolean();
                if (!isThought && part.TryGetProperty("text", out var textProp))
                {
                    outputText = textProp.GetString() ?? string.Empty;
                }
            }

            return outputText.Trim();
        }

        private static string CleanHeadline(string raw, int maxWords)
        {
            var singleLine = raw.Replace("\r", " ").Replace("\n", " ").Trim();
            singleLine = singleLine.Trim('"', '\'', '.', ' ');
            var words = singleLine.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length <= maxWords)
                return string.Join(" ", words);

            return string.Join(" ", words.Take(maxWords));
        }

        private static string StripCodeFences(string text)
        {
            var cleaned = text.Trim();
            if (cleaned.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
            {
                cleaned = cleaned.Substring(7);
            }
            else if (cleaned.StartsWith("```"))
            {
                cleaned = cleaned.Substring(3);
            }

            if (cleaned.EndsWith("```"))
            {
                cleaned = cleaned.Substring(0, cleaned.Length - 3);
            }

            return cleaned.Trim();
        }
    }
}
