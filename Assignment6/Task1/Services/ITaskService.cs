using Task1.DTOs;
using Task1.Models;

namespace Task1.Services
{
    public interface ITaskService
    {
        Task<PagedResult<TaskSummaryDTO>> GetAllAsync(
            TaskFilterParam param,
            int userId);

        Task<TaskItemDTO?> GetByIdAsync(
            int id,
            int userId);

        Task<TaskItemDTO> CreateAsync(
            CreateTaskRequestDTO request,
            int userId);

        Task<TaskItemDTO?> UpdateAsync(
            int id,
            UpdateTaskRequestDTO request,
            int userId);

        Task<bool> DeleteAsync(
            int id,
            int userId);
    }
}