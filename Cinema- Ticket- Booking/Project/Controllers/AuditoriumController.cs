using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Services.Interfaces;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/auditoriums")]
    public class AuditoriumController : ControllerBase
    {
        private readonly IAuditoriumService _auditoriumService;

        public AuditoriumController(IAuditoriumService auditoriumService)
        {
            _auditoriumService = auditoriumService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditoriumDTO>>> GetAll()
        {
            var result = await _auditoriumService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AuditoriumDTO>> GetById(int id)
        {
            var result = await _auditoriumService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<AuditoriumDTO>> Create([FromBody] AuditoriumDTO dto)
        {
            var result = await _auditoriumService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<AuditoriumDTO>> Update(int id, [FromBody] AuditoriumDTO dto)
        {
            var result = await _auditoriumService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _auditoriumService.DeleteAsync(id);
            return NoContent();
        }
    }
}