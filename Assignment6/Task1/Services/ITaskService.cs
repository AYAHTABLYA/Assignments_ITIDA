using Microsoft.AspNetCore.Mvc;
using Task1.Models;

namespace Task1.Services
{
    public interface ITaskService
    {
        Task<TaskApi> CreateTask(TaskApi task);
        Task<PagedResult<TaskApi>> GetTasksAsync(TaskFilterParam param);
    }
}
