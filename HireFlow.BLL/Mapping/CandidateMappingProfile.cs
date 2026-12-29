using AutoMapper;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Mapping
{
    public class CandidateMappingProfile : Profile
    {
        public CandidateMappingProfile()
        {
            // Entity -> ReadDTO (for GET)
            CreateMap<CandidateProfile, CandidateProfileReadDTO>();

            // CreateDTO / UpdateDTO -> Entity (protecting system-managed photo path)
            CreateMap<CandidateProfileCreateDTO, CandidateProfile>()
                .ForMember(dest => dest.ProfilePhotoPath, opt => opt.Ignore());

            CreateMap<CandidateProfileUpdateDTO, CandidateProfile>()
                .ForMember(dest => dest.ProfilePhotoPath, opt => opt.Ignore());

            // Child collections (bidirectional)
            CreateMap<CandidateLink, CandidateLinkDTO>().ReverseMap();
            CreateMap<CandidateProject, CandidateProjectDTO>().ReverseMap();
            CreateMap<CandidateEducation, CandidateEducationDTO>().ReverseMap();
            CreateMap<CandidateCertification, CandidateCertificationDTO>().ReverseMap();
            CreateMap<CandidateActivity, CandidateActivityDTO>().ReverseMap();
        }
    }
}
