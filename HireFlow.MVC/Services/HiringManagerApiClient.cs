using HireFlow.Common.DTOs;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class HiringManagerApiClient
    {
        private readonly HttpClient _httpClient;

        public HiringManagerApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Interviews
        public async Task<List<InterviewDto>> GetInterviewsAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<List<InterviewDto>>("api/Interviews");
            return data ?? new List<InterviewDto>();
        }

        public async Task<InterviewDto?> GetInterviewByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Interviews/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<InterviewDto>();
        }

        public async Task<(bool Success, string? ErrorMessage)> ScheduleInterviewAsync(CreateInterviewDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Interviews", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        public async Task<(bool Success, string? ErrorMessage)> RescheduleInterviewAsync(int id, CreateInterviewDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Interviews/{id}/reschedule", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        public async Task<bool> CancelInterviewAsync(int id)
        {
            var response = await _httpClient.PutAsync($"api/Interviews/{id}/cancel", null);
            return response.IsSuccessStatusCode;
        }

        // Evaluations
        public async Task<List<CandidateEvaluationDto>> GetAllEvaluationsAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<List<CandidateEvaluationDto>>("api/CandidateEvaluations");
            return data ?? new List<CandidateEvaluationDto>();
        }

        public async Task<List<CandidateEvaluationDto>> GetEvaluationsByInterviewAsync(int interviewId)
        {
            var data = await _httpClient.GetFromJsonAsync<List<CandidateEvaluationDto>>($"api/CandidateEvaluations/interview/{interviewId}");
            return data ?? new List<CandidateEvaluationDto>();
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateEvaluationAsync(CreateCandidateEvaluationDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/CandidateEvaluations", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        // Decisions
        public async Task<List<CandidateDecisionDto>> GetDecisionsAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<List<CandidateDecisionDto>>("api/CandidateDecisions");
            return data ?? new List<CandidateDecisionDto>();
        }

        public async Task<(bool Success, string? ErrorMessage)> SaveDecisionAsync(CreateCandidateDecisionDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/CandidateDecisions", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        // Job Offers
        public async Task<List<JobOfferDto>> GetOffersAsync()
        {
            var data = await _httpClient.GetFromJsonAsync<List<JobOfferDto>>("api/JobOffers");
            return data ?? new List<JobOfferDto>();
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateOfferAsync(CreateJobOfferDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/JobOffers", dto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateOfferStatusAsync(int id, string status)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/JobOffers/{id}/status", status);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, await response.Content.ReadAsStringAsync());
        }
    }
}
