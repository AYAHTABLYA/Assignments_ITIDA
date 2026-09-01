using Project.DTOs;
using Project.Models;
using static Project.DTOs.AuditoriumDTO;

namespace Project.Services.Interfaces
{
    public interface IAuditoriumService
    {
        
            Task<IEnumerable<AuditoriumDTO>> GetAllAsync();
            Task<AuditoriumDTO> GetByIdAsync(int id);
            Task<AuditoriumDTO> CreateAsync(AuditoriumDTO dto);
            Task<AuditoriumDTO> UpdateAsync(int id, AuditoriumDTO dto);
            Task DeleteAsync(int id);
        
    }
}
