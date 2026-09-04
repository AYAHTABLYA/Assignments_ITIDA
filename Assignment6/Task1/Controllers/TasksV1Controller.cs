
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task1.DTOs;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [ApiVersion(1.0, Deprecated = true)]
    [Route("api/v{version:apiVersion}/tasks")]
    [Authorize]
    public class TasksV1Controller : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksV1Controller(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskSummaryDTO>>> GetAll(
            [FromQuery] TaskFilterParam param)
        {
            var userId = GetCurrentUserId();

            var result = await _taskService.GetAllAsync(
                param,
                userId);

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDTO>> CreateTask(
            [FromBody] CreateTaskRequestDTO request)
        {
            var userId = GetCurrentUserId();

            var created = await _taskService.CreateAsync(
                request,
                userId);

            return CreatedAtAction(
                nameof(CreateTask),
                new { id = created.Id },
                created);
        }
    }
}

