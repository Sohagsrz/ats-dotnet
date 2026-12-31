using AutoMapper;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF.Models;

namespace HireFlow.BLL.Mapping
{
    public class NotificationMappingProfile : Profile
    {
        public NotificationMappingProfile()
        {
            CreateMap<Notification, NotificationReadDTO>();
            CreateMap<NotificationCreateDTO, Notification>();
        }
    }
}
