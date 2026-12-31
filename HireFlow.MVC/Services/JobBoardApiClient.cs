using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class JobBoardApiClient
    {
        private readonly HttpClient _httpClient;

        public JobBoardApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<JobPostingReadDTO>> BrowseAsync(
            string? search,
            int? departmentId,
            string? location,
            string? jobType,
            int? skillId)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
            if (departmentId.HasValue) query.Add($"departmentId={departmentId.Value}");
            if (!string.IsNullOrWhiteSpace(location)) query.Add($"location={Uri.EscapeDataString(location)}");
            if (!string.IsNullOrWhiteSpace(jobType)) query.Add($"jobType={Uri.EscapeDataString(jobType)}");
            if (skillId.HasValue) query.Add($"skillId={skillId.Value}");

            var url = query.Count == 0 ? "api/jobs" : $"api/jobs?{string.Join("&", query)}";
            return await _httpClient.GetFromJsonAsync<List<JobPostingReadDTO>>(url) ?? new List<JobPostingReadDTO>();
        }

        public async Task<JobPostingReadDTO?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/jobs/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<JobPostingReadDTO>();
        }

        public async Task<List<DepartmentReadDTO>> GetDepartmentsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<DepartmentReadDTO>>("api/jobs/departments") ?? DepartmentCatalog.GetAll();
            }
            catch
            {
                return DepartmentCatalog.GetAll();
            }
        }

        public async Task<List<SelectOptionDTO>> GetLocationsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<SelectOptionDTO>>("api/jobs/locations") ?? LocationCatalog.GetAll();
            }
            catch
            {
                return LocationCatalog.GetAll();
            }
        }

        public async Task<List<SelectOptionDTO>> GetJobTypesAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<SelectOptionDTO>>("api/jobs/job-types") ?? JobTypeCatalog.GetOptions(valueAsName: true);
            }
            catch
            {
                return JobTypeCatalog.GetOptions(valueAsName: true);
            }
        }

        public async Task<List<SkillReadDTO>> GetSkillsAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<SkillReadDTO>>("api/jobs/skills") ?? SkillCatalog.GetAll();
            }
            catch
            {
                return SkillCatalog.GetAll();
            }
        }

        public async Task<SkillGapReadDTO?> GetSkillGapAsync(int id, string userId)
        {
            var response = await _httpClient.GetAsync($"api/jobs/{id}/skill-gap/{Uri.EscapeDataString(userId)}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SkillGapReadDTO>();
        }
    }
}
