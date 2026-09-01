using AutoMapper;
using Project.DTOs;
using Project.Models;

namespace Project.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<Movie, MovieV1ResponseDTO>();
            CreateMap<Movie, MovieV2ResponseDTO>();
            CreateMap<MovieRequestDTO, Movie>();
                //.ForMember(dest => dest.Id, opt => opt.Ignore())
                //.ForMember(dest => dest.Shows, opt => opt.Ignore())
                //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

           
            CreateMap<Auditorium, AuditoriumDTO>();
            CreateMap<AuditoriumDTO, Auditorium>();
                //.ForMember(dest => dest.Id, opt => opt.Ignore())
                //.ForMember(dest => dest.Show, opt => opt.Ignore())
                //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<ShowTime, ShowTimeDTO>()
     .ForMember(dest => dest.MovieId, opt => opt.MapFrom(src => src.MovieID))
     .ForMember(dest => dest.AuditoriumId, opt => opt.MapFrom(src => src.AuidtoriumID))
     .ForMember(dest => dest.MovieName, opt => opt.MapFrom(src => src.Movie != null ? src.Movie.Name : null))
     .ForMember(dest => dest.AuditoriumRoomNumber, opt => opt.MapFrom(src => src.Auditorium != null ? (int?)src.Auditorium.RoomNumber : null));

            CreateMap<ShowTimeDTO, ShowTime>();
                //.ForMember(dest => dest.Id, opt => opt.Ignore())
                //.ForMember(dest => dest.MovieID, opt => opt.MapFrom(src => src.MovieId))
                //.ForMember(dest => dest.AuidtoriumID, opt => opt.MapFrom(src => src.AuditoriumId));
                //.ForMember(dest => dest.Movie, opt => opt.Ignore())
                //.ForMember(dest => dest.Auditorium, opt => opt.Ignore())
                //.ForMember(dest => dest.Bookings, opt => opt.Ignore())
                //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<Customer, CustomerDTO>();
            CreateMap<CustomerDTO, Customer>();
                //.ForMember(dest => dest.Id, opt => opt.Ignore())
                //.ForMember(dest => dest.Bookings, opt => opt.Ignore())
                //.ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                //.ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

          
            CreateMap<Booking, BookingDTO>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.Name : null))
                .ForMember(dest => dest.MovieName, opt => opt.MapFrom(src => src.ShowTime != null && src.ShowTime.Movie != null ? src.ShowTime.Movie.Name : null))
                .ForMember(dest => dest.AuditoriumRoomNumber, opt => opt.MapFrom(src => src.ShowTime != null && src.ShowTime.Auditorium != null ? (int?)src.ShowTime.Auditorium.RoomNumber : null))
                .ForMember(dest => dest.ShowTimeDate, opt => opt.MapFrom(src => src.ShowTime != null ? (DateTime?)src.ShowTime.Time : null));
        }
    }
}