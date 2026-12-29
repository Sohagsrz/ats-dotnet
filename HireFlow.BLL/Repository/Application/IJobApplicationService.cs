using HireFlow.Common.DTOs;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Application
{
    public interface IJobApplicationService
    {
        List<JobApplicationReadDTO> GetAllByUserId(string userId);
        JobApplicationReadDTO? GetById(string userId, int applicationId);
        JobApplicationReadDTO? GetOrInitForJob(string userId, int jobPostingId);
        (bool Success, string? ErrorMessage, JobApplicationReadDTO? Data) SaveDraft(string userId, JobApplicationDraftDTO dto);
        (bool Success, string? ErrorMessage, JobApplicationReadDTO? Data) Send(string userId, JobApplicationSendDTO dto);
        (bool Success, string? ErrorMessage) Withdraw(string userId, int applicationId);
    }
}
