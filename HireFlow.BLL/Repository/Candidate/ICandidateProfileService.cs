using HireFlow.Common.DTOs;

namespace HireFlow.BLL.Repository.Candidate
{
    public interface ICandidateProfileService
    {
        CandidateProfileReadDTO? GetByUserId(string userId);
        void Create(string userId, CandidateProfileCreateDTO dto);
        void Update(string userId, CandidateProfileUpdateDTO dto);
        bool Exists(string userId);
    }
}
