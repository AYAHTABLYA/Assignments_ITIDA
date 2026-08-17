using Task1.Models;
using Task1.Repositories;

namespace Task1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        private static readonly Dictionary<string, Func<TaskApi, object>> SortableFields =
            new(StringComparer.OrdinalIgnoreCase)
        {
            { "title", t => t.Title },
            { "duedate", t => t.DueDate },
            { "createdat", t => t.CreatedAt },
            { "status", t => t.Status }
        };

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public PagedResult<TaskApi> GetTasks(TaskFilterParam param)
        {
            IEnumerable<TaskApi> tasks = _taskRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(param.Search))
                tasks = tasks.Where(t => t.Title.Contains(param.Search, StringComparison.OrdinalIgnoreCase));

            if (param.IsCompleted.HasValue)
                tasks = tasks.Where(t => t.IsCompleted == param.IsCompleted.Value);

            if (param.CreatedAfter.HasValue)
                tasks = tasks.Where(t => t.CreatedAt >= param.CreatedAfter.Value);

            if (param.CreatedBefore.HasValue)
                tasks = tasks.Where(t => t.CreatedAt <= param.CreatedBefore.Value);

            var totalCount = tasks.Count();   

            if (!string.IsNullOrWhiteSpace(param.SortBy) && SortableFields.TryGetValue(param.SortBy, out var keySelector))
                tasks = tasks.OrderBy(keySelector);
            else
                tasks = tasks.OrderBy(t => t.CreatedAt);

            tasks = tasks.Skip((param.page - 1) * param.PageSize).Take(param.PageSize).ToList();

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