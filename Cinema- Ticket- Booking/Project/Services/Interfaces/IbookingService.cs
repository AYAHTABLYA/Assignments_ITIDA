using Project.DTOs;
using Project.Models;
using Project.Models.Filters;
using Project.Models.Pagination;

namespace Project.Services.Interfaces
{
    public interface IBookingService
    {
        Task<PagedResult<BookingDTO>> GetAllAsync(BookingFilter filter);
        Task<BookingDTO> GetByIdAsync(int id);
        Task<BookingDTO> CreateAsync(BookingDTO dto);
        Task<BookingDTO> ConfirmAsync(int id);
        Task<BookingDTO> CancelAsync(int id);
    }
}
