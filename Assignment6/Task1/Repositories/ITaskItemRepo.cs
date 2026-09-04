using Task1.Models;

namespace Task1.Repositories
{
    public interface ITaskItemRepo
    {
        public Task<TaskItem> CreateTask(TaskItem product);
        public Task<IEnumerable<TaskItem>> GetAll();

        public Task<TaskItem> GetTaskById(int id);
    }
}
