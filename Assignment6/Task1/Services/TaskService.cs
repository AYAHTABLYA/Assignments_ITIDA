using Task1.Models;
using Task1.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Task1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskApi> CreateTask(TaskApi task)
        {
            return await _taskRepository.CreateAsync(task);
        }
       

        public  async Task<PagedResult<TaskApi>> GetTasksAsync(TaskFilterParam param)
        {
            IQueryable<TaskApi> tasks = _taskRepository.GetAllQueryable();

            if (!string.IsNullOrWhiteSpace(param.Search))
                tasks = tasks.Where(t => t.Title.ToLower().Contains(param.Search.ToLower()));

            if (param.IsCompleted.HasValue)
                tasks = tasks.Where(t => t.IsCompleted == param.IsCompleted.Value);

            if (param.CreatedAfter.HasValue)
                tasks = tasks.Where(t => t.CreatedAt >= param.CreatedAfter.Value);

            if (param.CreatedBefore.HasValue)
                tasks = tasks.Where(t => t.CreatedAt <= param.CreatedBefore.Value);

            var totalCount = await tasks.CountAsync();

            tasks = (param.SortBy?.ToLower()) switch
            {
                "title" => tasks.OrderBy(t => t.Title),
                "duedate" => tasks.OrderBy(t => t.DueDate),
                "status" => tasks.OrderBy(t => t.Status),
                _ => tasks.OrderBy(t => t.CreatedAt)
            };
            var items = await tasks
            .Skip((param.page - 1) * param.PageSize)
            .Take(param.PageSize)
            .ToListAsync();

            return new PagedResult<TaskApi>
            {
                Items = tasks,
                Page = param.page,
                PageSize = param.PageSize,
                TotalCount = totalCount
            };
        }
    }
}