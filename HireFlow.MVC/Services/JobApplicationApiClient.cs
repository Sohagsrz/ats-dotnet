using HireFlow.Common.DTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class JobApplicationApiClient
    {
        private readonly HttpClient _httpClient;

        public JobApplicationApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<JobApplicationReadDTO>> GetAllByUserIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<JobApplicationReadDTO>>() ?? new List<JobApplicationReadDTO>();
        }

        public async Task<JobApplicationReadDTO?> GetForJobAsync(string userId, int jobPostingId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/job/{jobPostingId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<JobApplicationReadDTO>();
        }

        public async Task<JobApplicationReadDTO?> GetByIdAsync(string userId, int applicationId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<JobApplicationReadDTO>();
        }

        public async Task<(bool Success, string? ErrorMessage)> SaveDraftAsync(string userId, JobApplicationDraftDTO dto)
        {
            using var form = BuildMultipartForm(dto.JobPostingId, dto.ApplicationStatement, dto.ResumeFile);
            var response = await _httpClient.PutAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/draft", form);
            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        public async Task<(bool Success, string? ErrorMessage)> SendAsync(string userId, JobApplicationSendDTO dto)
        {
            using var form = BuildMultipartForm(dto.JobPostingId, dto.ApplicationStatement, dto.ResumeFile);
            var response = await _httpClient.PostAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/send", form);
            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        public async Task<(bool Success, string? ErrorMessage)> WithdrawAsync(string userId, int applicationId)
        {
            var response = await _httpClient.PutAsync(
                $"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}/withdraw-application",
                null);

            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        public async Task<(byte[] Bytes, string ContentType, string FileName)?> GetResumeAsync(string userId, int applicationId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}/resume");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var bytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                ?? "resume.pdf";
            return (bytes, contentType, fileName);
        }

        public async Task<List<ApplicantInterviewReadDTO>> GetInterviewsAsync(string userId, int applicationId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}/interviews");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return new List<ApplicantInterviewReadDTO>();

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<ApplicantInterviewReadDTO>>() ?? new List<ApplicantInterviewReadDTO>();
        }

        public async Task<ApplicantOfferReadDTO?> GetOfferAsync(string userId, int applicationId)
        {
            var response = await _httpClient.GetAsync($"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}/offer");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ApplicantOfferReadDTO>();
        }

        public async Task<(bool Success, string? ErrorMessage)> RespondToOfferAsync(string userId, int applicationId, bool accept)
        {
            var payload = new OfferResponseDTO { Accept = accept };
            var response = await _httpClient.PutAsJsonAsync(
                $"api/jobapplications/user/{Uri.EscapeDataString(userId)}/{applicationId}/offer/respond",
                payload);

            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        private static MultipartFormDataContent BuildMultipartForm(int jobPostingId, string? statement, IFormFile? resumeFile)
        {
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(jobPostingId.ToString()), "JobPostingId");

            if (statement != null)
                form.Add(new StringContent(statement), "ApplicationStatement");

            if (resumeFile != null && resumeFile.Length > 0)
            {
                var streamContent = new StreamContent(resumeFile.OpenReadStream());
                if (!string.IsNullOrWhiteSpace(resumeFile.ContentType))
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(resumeFile.ContentType);

                form.Add(streamContent, "ResumeFile", Path.GetFileName(resumeFile.FileName));
            }

            return form;
        }
    }
}
