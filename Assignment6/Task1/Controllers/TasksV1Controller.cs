
using Asp.Versioning;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [ApiVersion(1.0, Deprecated = true)]
    [Route("api/v{version:apiVersion}/tasks")]
    public class TasksV1Controller : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksV1Controller(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        public IActionResult GetTasks([FromQuery] TaskFilterParam param)
        {
            var tasks = _taskService.GetTasks(param);
            return Ok(tasks);


        }
    


    }
}
