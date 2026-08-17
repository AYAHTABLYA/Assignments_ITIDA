
using Task1.Models;

namespace Task1.Repositories
{
    public interface ITaskRepository
    {
        IEnumerable<TaskApi> GetAll();
    }
}
