using Project.DTOs;
using Project.Models;

namespace Project.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDTO>> GetAllAsync();
        Task<CustomerDTO> GetByIdAsync(int id);
        Task<CustomerDTO> CreateAsync(CustomerDTO dto);
        Task<CustomerDTO> GetOrCreateAsync(CustomerDTO dto);
        Task<IEnumerable<BookingDTO>> GetBookingsForCustomerAsync(int customerId);
    }
}
