using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Task1.DTOs;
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
        public async Task<ActionResult<PagedResult<TaskSummaryDTO>>> GetAll([FromQuery] TaskFilterParam param)
        {
            var result = await _taskService.GetAllAsync(param);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDTO>> CreateTask([FromBody] CreateTaskRequestDTO request)
        {
            var created = await _taskService.CreateAsync(request);
            return Ok(created);
        }
    }
}