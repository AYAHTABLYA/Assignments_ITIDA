using Task1.DTOs;
using Task1.Models;

namespace Task1.Services
{
    public interface ITaskService
    {
        Task<PagedResult<TaskSummaryDTO>> GetAllAsync(TaskFilterParam param);
        Task<TaskItemDTO?> GetByIdAsync(int id);
        Task<TaskItemDTO> CreateAsync(CreateTaskRequestDTO request);
        Task<TaskItemDTO?> UpdateAsync(int id, UpdateTaskRequestDTO request);
        Task<bool> DeleteAsync(int id);
    }
}