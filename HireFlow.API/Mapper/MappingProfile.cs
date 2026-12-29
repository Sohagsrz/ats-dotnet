using AutoMapper;
using HireFlow.Common.DTO.JobPosting;
using HireFlow.Common.DTO.Pipeline;
using HireFlow.DAL.Models;

namespace HireFlow.API.Mapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateJobPosting, JobPosting>();
        CreateMap<UpdateJobPosting, JobPosting>();
        CreateMap<JobPosting, JobPostingDTO>()
            .ForMember(dest => dest.RequiredSkillIds,
                opt => opt.MapFrom(src => src.RequiredSkills.Select(rs => rs.SkillId).ToList()));

        CreateMap<CreateApplicant, JobApplication>();
        CreateMap<JobApplication, ApplicantDTO>();
    }
}
