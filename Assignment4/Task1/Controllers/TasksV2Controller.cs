using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [ApiVersion(2.0)]
    [Route("api/v{version:apiVersion}/tasks")]
    public class TasksV2Controller : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksV2Controller(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public IActionResult GetTasks()
        {
            var tasks = _taskService.GetTasks();

            return Ok(tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Status,
                t.DueDate,
                t.CreatedAt
            }));
        }
    }
}
