using AutoMapper;
using HireFlow.Common.DTOs.Admin;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Mapping;

public class AdminMappingProfile : Profile
{
    public AdminMappingProfile()
    {
        CreateMap<Department, DepartmentDTO>();
        CreateMap<DepartmentUpsertDTO, Department>();

        CreateMap<Skill, SkillDTO>();
        CreateMap<SkillUpsertDTO, Skill>();

        CreateMap<AuditLog, AuditLogDTO>();

        CreateMap<SystemSetting, SystemSettingDTO>();
        CreateMap<SystemSettingUpsertDTO, SystemSetting>();
    }
}
