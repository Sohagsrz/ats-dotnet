using AutoMapper;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Mapping
{
    public class HiringManagerMappingProfile : Profile
    {
        public HiringManagerMappingProfile()
        {
            CreateMap<Interview, InterviewDto>().ReverseMap();
            CreateMap<CreateInterviewDto, Interview>();

            CreateMap<CandidateEvaluation, CandidateEvaluationDto>().ReverseMap();

            CreateMap<JobOffer, JobOfferDto>().ReverseMap();
            CreateMap<CreateJobOfferDto, JobOffer>();

            CreateMap<CandidateDecision, CandidateDecisionDto>().ReverseMap();
        }
    }
}
