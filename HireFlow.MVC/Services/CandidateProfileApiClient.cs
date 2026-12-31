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
    public class CandidateProfileApiClient
    {
        private readonly HttpClient _httpClient;

        public CandidateProfileApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CandidateProfileReadDTO?> GetByUserIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/candidateprofiles/{Uri.EscapeDataString(userId)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CandidateProfileReadDTO>();
        }

        public async Task<CandidateProfileReadDTO?> GetFormByUserIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/candidateprofiles/{Uri.EscapeDataString(userId)}/form");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CandidateProfileReadDTO>();
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateAsync(string userId, CandidateProfileCreateDTO dto)
        {
            using var form = BuildMultipartForm(
                dto.FullName,
                dto.Phone,
                dto.BirthDate,
                dto.Address,
                dto.ExperienceYears,
                dto.PortfolioUrl,
                dto.LinkedInUrl,
                dto.OtherLinks,
                dto.Projects,
                dto.SelectedSkillIds,
                dto.Education,
                dto.Certifications,
                dto.Activities,
                dto.ProfilePhoto);

            var response = await _httpClient.PostAsync($"api/candidateprofiles/{Uri.EscapeDataString(userId)}", form);
            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateAsync(string userId, CandidateProfileUpdateDTO dto)
        {
            using var form = BuildMultipartForm(
                dto.FullName,
                dto.Phone,
                dto.BirthDate,
                dto.Address,
                dto.ExperienceYears,
                dto.PortfolioUrl,
                dto.LinkedInUrl,
                dto.OtherLinks,
                dto.Projects,
                dto.SelectedSkillIds,
                dto.Education,
                dto.Certifications,
                dto.Activities,
                dto.ProfilePhoto);

            var response = await _httpClient.PutAsync($"api/candidateprofiles/{Uri.EscapeDataString(userId)}", form);
            if (response.IsSuccessStatusCode)
                return (true, null);

            var error = await response.Content.ReadAsStringAsync();
            return (false, string.IsNullOrWhiteSpace(error) ? response.ReasonPhrase : error);
        }

        public async Task<(byte[] Bytes, string ContentType)?> GetPhotoAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/candidateprofiles/{Uri.EscapeDataString(userId)}/photo");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            var bytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            return (bytes, contentType);
        }

        private static MultipartFormDataContent BuildMultipartForm(
            string fullName,
            string phone,
            DateTime? birthDate,
            string address,
            int? experienceYears,
            string? portfolioUrl,
            string? linkedInUrl,
            List<CandidateLinkDTO> otherLinks,
            List<CandidateProjectDTO> projects,
            List<int> selectedSkillIds,
            List<CandidateEducationDTO> education,
            List<CandidateCertificationDTO> certifications,
            List<CandidateActivityDTO> activities,
            IFormFile? profilePhoto)
        {
            var form = new MultipartFormDataContent();

            AddString(form, "FullName", fullName);
            AddString(form, "Phone", phone);
            AddString(form, "BirthDate", birthDate?.ToString("yyyy-MM-dd"));
            AddString(form, "Address", address);
            AddString(form, "ExperienceYears", experienceYears?.ToString());
            AddString(form, "PortfolioUrl", portfolioUrl);
            AddString(form, "LinkedInUrl", linkedInUrl);

            for (int i = 0; i < otherLinks.Count; i++)
            {
                AddString(form, $"OtherLinks[{i}].Name", otherLinks[i].Name);
                AddString(form, $"OtherLinks[{i}].Url", otherLinks[i].Url);
            }

            for (int i = 0; i < projects.Count; i++)
            {
                AddString(form, $"Projects[{i}].Name", projects[i].Name);
                AddString(form, $"Projects[{i}].Description", projects[i].Description);
            }

            for (int i = 0; i < selectedSkillIds.Count; i++)
            {
                AddString(form, $"SelectedSkillIds[{i}]", selectedSkillIds[i].ToString());
            }

            for (int i = 0; i < education.Count; i++)
            {
                AddString(form, $"Education[{i}].DegreeName", education[i].DegreeName);
                AddString(form, $"Education[{i}].Institution", education[i].Institution);
                AddString(form, $"Education[{i}].Result", education[i].Result);
                AddString(form, $"Education[{i}].PassingYear", education[i].PassingYear?.ToString());
                AddString(form, $"Education[{i}].Duration", education[i].Duration);
            }

            for (int i = 0; i < certifications.Count; i++)
            {
                AddString(form, $"Certifications[{i}].Name", certifications[i].Name);
                AddString(form, $"Certifications[{i}].Provider", certifications[i].Provider);
                AddString(form, $"Certifications[{i}].VerificationLink", certifications[i].VerificationLink);
            }

            for (int i = 0; i < activities.Count; i++)
            {
                AddString(form, $"Activities[{i}].Description", activities[i].Description);
            }

            if (profilePhoto != null && profilePhoto.Length > 0)
            {
                var streamContent = new StreamContent(profilePhoto.OpenReadStream());
                if (!string.IsNullOrWhiteSpace(profilePhoto.ContentType))
                {
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(profilePhoto.ContentType);
                }
                form.Add(streamContent, "ProfilePhoto", Path.GetFileName(profilePhoto.FileName));
            }

            return form;
        }

        private static void AddString(MultipartFormDataContent form, string key, string? value)
        {
            if (value != null)
            {
                form.Add(new StringContent(value), key);
            }
        }
    }
}
