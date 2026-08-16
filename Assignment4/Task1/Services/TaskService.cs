using Task1.Models;
using Task1.Repositories;

namespace Task1.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public IEnumerable<TaskApi> GetTasks()
        {
            return _taskRepository.GetAll();
        }
    }
}