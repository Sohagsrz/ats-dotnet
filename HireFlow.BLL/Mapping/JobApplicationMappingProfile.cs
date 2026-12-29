using AutoMapper;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Mapping
{
    public class JobApplicationMappingProfile : Profile
    {
        public JobApplicationMappingProfile()
        {
            CreateMap<JobApplication, JobApplicationReadDTO>();
        }
    }
}
