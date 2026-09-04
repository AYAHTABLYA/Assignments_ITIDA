using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Task1.DTOs;
using Task1.Helper;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [Route("api/task")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IAuthorizationService _authz;

        public TaskController(
            ITaskService taskService,
            IAuthorizationService authz)
        {
            _taskService = taskService;
            _authz = authz;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService
                .GetByIdForAuthorizationAsync(id);

            if (task == null)
                return NotFound();

            var result = await _authz.AuthorizeAsync(
                User,
                task,
                Operation.Read);

            if (!result.Succeeded)
                return Forbid();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateTaskRequestDTO request)
        {
            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var task = await _taskService.CreateAsync(
                request,
                userId);

            return Created(
                $"/api/task/{task.Id}",
                task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateTaskRequestDTO request)
        {
            var task = await _taskService
                .GetByIdForAuthorizationAsync(id);

            if (task == null)
                return NotFound();

            var result = await _authz.AuthorizeAsync(
                User,
                task,
                Operation.Update);

            if (!result.Succeeded)
                return Forbid();

            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var updatedTask = await _taskService.UpdateAsync(
                id,
                request,
                userId);

            return Ok(updatedTask);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _taskService
                .GetByIdForAuthorizationAsync(id);

            if (task == null)
                return NotFound();

            var result = await _authz.AuthorizeAsync(
                User,
                task,
                Operation.Delete);

            if (!result.Succeeded)
                return Forbid();

            var userId = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!);

            var deleted = await _taskService.DeleteAsync(
                id,
                userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}