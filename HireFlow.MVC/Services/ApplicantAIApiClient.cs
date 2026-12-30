using HireFlow.Common.DTOs;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class ApplicantAIApiClient
    {
        private readonly HttpClient _httpClient;

        public ApplicantAIApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ProfileSummaryResultDTO> CreateProfileSummaryAsync(string userId, CandidateProfileReadDTO profileForm)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"api/applicantai/{Uri.EscapeDataString(userId)}/profile-summary",
                profileForm);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new ProfileSummaryResultDTO
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(error) ? "Unable to generate summary." : error
                };
            }

            return await response.Content.ReadFromJsonAsync<ProfileSummaryResultDTO>()
                ?? new ProfileSummaryResultDTO { Success = false, Message = "Empty response from AI service." };
        }

        public async Task<(bool Success, string? ErrorMessage, SkillFitAnalysisReadDTO? Data)> CheckSkillFitAsync(string userId, JobApplicationSendDTO dto)
        {
            using var form = new MultipartFormDataContent();
            form.Add(new StringContent(dto.JobPostingId.ToString()), "JobPostingId");
            form.Add(new StringContent(dto.ApplicationStatement ?? string.Empty), "ApplicationStatement");

            if (dto.ResumeFile != null && dto.ResumeFile.Length > 0)
            {
                var streamContent = new StreamContent(dto.ResumeFile.OpenReadStream());
                if (!string.IsNullOrWhiteSpace(dto.ResumeFile.ContentType))
                {
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(dto.ResumeFile.ContentType);
                }

                form.Add(streamContent, "ResumeFile", Path.GetFileName(dto.ResumeFile.FileName));
            }

            var response = await _httpClient.PostAsync(
                $"api/applicantai/{Uri.EscapeDataString(userId)}/check-skill-fit",
                form);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error, null);
            }

            var data = await response.Content.ReadFromJsonAsync<SkillFitAnalysisReadDTO>();
            return (true, null, data);
        }
    }
}
