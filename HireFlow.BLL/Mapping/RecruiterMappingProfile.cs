using AutoMapper;
using HireFlow.Common.DTO.JobPosting;
using HireFlow.DAL.EF.Models;
using System.Linq;

namespace HireFlow.BLL.Mapping
{
    public class RecruiterMappingProfile : Profile
    {
        public RecruiterMappingProfile()
        {
            CreateMap<CreateJobPosting, JobPosting>();
            CreateMap<UpdateJobPosting, JobPosting>();
            CreateMap<JobPosting, JobPostingDTO>()
                .ForMember(dest => dest.RequiredSkillIds,
                    opt => opt.MapFrom(src => src.RequiredSkills.Select(rs => rs.SkillId).ToList()));
        }
    }
}
