using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Task1.DTOs;
using Task1.Models;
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
        public async Task<ActionResult<PagedResult<TaskApi>>> GetAll([FromQuery] TaskFilterParam param)
        {
            var result = await _taskService.GetTasksAsync(param);
            return Ok(result);
        }




        [HttpPost]
        public async Task<ActionResult<TaskRequestDTO>> CreateTask([FromBody] TaskApi task)
        {
            // Assuming you have a method to create a task in your service
            var createdTask = await _taskService.CreateTask(task);

            return Ok(new TaskRequestDTO
            {
                Title = createdTask.Title,
                IsCompleted = createdTask.IsCompleted,
                Status = createdTask.Status,
                DueDate = createdTask.DueDate,
                CreatedAt = createdTask.CreatedAt
            });
        }
    }
}
