using Project.DTOs;
using Project.Models;

namespace Project.Services.Interfaces
{
    public interface IShowTimeService
    {

        Task<IEnumerable<ShowTimeDTO>> GetAllAsync();
        Task<ShowTimeDTO> GetByIdAsync(int id);
        Task<IEnumerable<ShowTimeDTO>> GetByAuditoriumAsync(int auditoriumId, DateTime? date);
        Task<ShowTimeDTO> CreateAsync(ShowTimeDTO dto);
        Task<ShowTimeDTO> UpdateAsync(int id, ShowTimeDTO dto);
        Task DeleteAsync(int id);
    }
}
