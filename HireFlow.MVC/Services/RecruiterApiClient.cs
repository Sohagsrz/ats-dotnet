using HireFlow.Common.DTO.JobPosting;
using HireFlow.Common.DTO.Pipeline;
using HireFlow.Common.Enums;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class RecruiterApiClient
    {
        private readonly HttpClient _httpClient;

        public RecruiterApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DashboardDTO> GetDashboardAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<DashboardDTO>("api/Pipeline/dashboard");
            return data ?? new DashboardDTO();
        }

        public async Task<List<JobPostingDTO>> GetJobsAsync(JobStatus? status = null, string? search = null)
        {
            var query = new List<string>();
            if (status.HasValue) query.Add($"status={(int)status.Value}");
            if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
            var url = "api/JobPosting" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

            var data = await _httpClient.GetFromJsonAsync<List<JobPostingDTO>>(url);
            return data ?? new List<JobPostingDTO>();
        }

        public async Task<JobPostingDTO?> GetJobByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/JobPosting/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<JobPostingDTO>();
        }

        public async Task<bool> CreateJobAsync(CreateJobPosting dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/JobPosting", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateJobAsync(int id, UpdateJobPosting dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/JobPosting/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CloseJobAsync(int id)
        {
            var response = await _httpClient.PatchAsync($"api/JobPosting/{id}/close", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ArchiveJobAsync(int id)
        {
            var response = await _httpClient.PatchAsync($"api/JobPosting/{id}/archive", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteJobAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/JobPosting/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ApplicantDTO>> GetApplicantsForJobAsync(
            int jobPostingId,
            string? skill = null,
            int? minExperience = null,
            ApplicationStage? stage = null,
            string? search = null)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(skill)) query.Add($"skill={Uri.EscapeDataString(skill)}");
            if (minExperience.HasValue) query.Add($"minExperience={minExperience.Value}");
            if (stage.HasValue) query.Add($"stage={(int)stage.Value}");
            if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");

            var url = $"api/Pipeline/job/{jobPostingId}/applicants" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            var data = await _httpClient.GetFromJsonAsync<List<ApplicantDTO>>(url);
            return data ?? new List<ApplicantDTO>();
        }

        public async Task<List<ApplicantDTO>> GetAllApplicantsAsync(int? jobId = null)
        {
            var url = jobId.HasValue ? $"api/Pipeline/applicants?jobId={jobId.Value}" : "api/Pipeline/applicants";
            var data = await _httpClient.GetFromJsonAsync<List<ApplicantDTO>>(url);
            return data ?? new List<ApplicantDTO>();
        }

        public async Task<bool> UpdateStageAsync(int applicationId, UpdateStageDTO dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Pipeline/applicants/{applicationId}/stage", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<ApplicantDTO?> AnalyzeAIAsync(int applicationId)
        {
            var response = await _httpClient.PostAsync($"api/Pipeline/applicants/{applicationId}/ai-analyze", null);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ApplicantDTO>();
        }

        public async Task<(byte[] Bytes, string ContentType, string FileName)?> GetResumeAsync(int applicationId)
        {
            var response = await _httpClient.GetAsync($"api/Pipeline/applicants/{applicationId}/resume");
            if (!response.IsSuccessStatusCode)
                return null;

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                ?? $"resume_{applicationId}.pdf";

            return (bytes, contentType, fileName);
        }
    }
}
