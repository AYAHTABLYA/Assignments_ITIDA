using Microsoft.AspNetCore.Mvc;
using Task1.Models;

namespace Task1.Services
{
    public interface ITaskService
    {
        PagedResult<TaskApi> GetTasks( TaskFilterParam param);
    }
}
