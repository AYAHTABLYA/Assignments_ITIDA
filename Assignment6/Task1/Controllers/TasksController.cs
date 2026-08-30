using Microsoft.AspNetCore.Mvc;
using Task1.DTOs;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET /api/tasks?search=meeting&isCompleted=false&page=1&pageSize=5
        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskSummaryDTO>>> GetAll([FromQuery] TaskFilterParam param)
        {
            var result = await _taskService.GetAllAsync(param);
            return Ok(result);
        }

        // GET /api/tasks/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDTO>> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            if (task is null) return NotFound();
            return Ok(task);
        }

        // POST /api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskItemDTO>> Create([FromBody] CreateTaskRequestDTO request)
        {
            var created = await _taskService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT /api/tasks/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItemDTO>> Update(int id, [FromBody] UpdateTaskRequestDTO request)
        {
            var updated = await _taskService.UpdateAsync(id, request);
            if (updated is null) return NotFound();
            return Ok(updated);
        }

        // DELETE /api/tasks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _taskService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}