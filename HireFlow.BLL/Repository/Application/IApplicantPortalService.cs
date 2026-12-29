using HireFlow.Common.DTOs;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Application
{
    public interface IApplicantPortalService
    {
        List<ApplicantInterviewReadDTO> GetInterviews(string userId, int applicationId);
        ApplicantOfferReadDTO? GetOffer(string userId, int applicationId);
        (bool Success, string? ErrorMessage, ApplicantOfferReadDTO? Data) RespondToOffer(string userId, int applicationId, bool accept);
    }
}
