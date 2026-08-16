using Task1.Models;

namespace Task1.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskApi> GetTasks();
    }
}
