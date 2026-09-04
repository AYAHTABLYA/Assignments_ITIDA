using AutoMapper;
using Task1.DTOs;
using Task1.Models;

namespace Task1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<TaskApi, TaskItemDTO>()
                .ForMember(
                    dest => dest.UserRole,
                    opt => opt.MapFrom(src => src.User.Role));

            CreateMap<TaskApi, TaskSummaryDTO>();

           
            CreateMap<CreateTaskRequestDTO, TaskApi>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(
                    dest => dest.DueDate,
                    opt => opt.MapFrom(src => src.DueDate ?? default));

            
            CreateMap<UpdateTaskRequestDTO, TaskApi>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(
                    dest => dest.UpdatedAt,
                    opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(
                    dest => dest.DueDate,
                    opt => opt.MapFrom(src => src.DueDate ?? default));
        }
    }
}