using Task1.DTOs;
using Task1.Models;

namespace Task1.Services
{
    public interface ITaskItemService
    {
        public Task<TaskItem> CreateTask(TaskItem product);


        public Task<IEnumerable<TaskItem>> GetAll();
        public Task<TaskItem> GetTaskById(int id);
        Task<TaskItemDTO?> GetByIdForAuthorizationAsync(int id);
    }
}
