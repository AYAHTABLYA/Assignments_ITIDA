using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task1.DTOs;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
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

            var result = await _taskService
                .GetAllAsync(param, userId);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDTO>> GetById(int id)
        {
            var userId = GetCurrentUserId();

            var task = await _taskService
                .GetByIdAsync(id, userId);

            if (task is null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDTO>> Create(
            [FromBody] CreateTaskRequestDTO request)
        {
            var userId = GetCurrentUserId();

            var created = await _taskService
                .CreateAsync(request, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItemDTO>> Update(
            int id,
            [FromBody] UpdateTaskRequestDTO request)
        {
            var userId = GetCurrentUserId();

            var updated = await _taskService
                .UpdateAsync(id, request, userId);

            if (updated is null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();

            var deleted = await _taskService
                .DeleteAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}