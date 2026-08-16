using Task1.Models;

namespace Task1.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly List<TaskApi> _tasks = new()
        {
            new TaskApi
            {
                Id = 1,
                Title = "Learn API Versioning",
                IsCompleted = false,
                Status = "pending",
                DueDate = DateTime.Now.AddDays(3),
                CreatedAt = DateTime.Now
            },

            new TaskApi
            {
                Id = 2,
                Title = "Practice Web API",
                IsCompleted = true,
                Status = "completed",
                DueDate = DateTime.Now.AddDays(1),
                CreatedAt = DateTime.Now
            },

            new TaskApi
            {
                Id = 3,
                Title = "Test V2 API",
                IsCompleted = false,
                Status = "in-progress",
                DueDate = DateTime.Now.AddDays(5),
                CreatedAt = DateTime.Now
            }
        };

        public IEnumerable<TaskApi> GetAll()
        {
            return _tasks;
        }
    }
}