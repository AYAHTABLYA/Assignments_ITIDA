using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Services.Interfaces;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/showtimes")]
    public class ShowTimeController : ControllerBase
    {
        private readonly IShowTimeService _showTimeService;

        public ShowTimeController(IShowTimeService showTimeService)
        {
            _showTimeService = showTimeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowTimeDTO>>> GetAll()
        {
            var result = await _showTimeService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ShowTimeDTO>> GetById(int id)
        {
            var result = await _showTimeService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("auditorium/{auditoriumId:int}")]
        public async Task<ActionResult<IEnumerable<ShowTimeDTO>>> GetByAuditorium(int auditoriumId, [FromQuery] DateTime? date)
        {
            var result = await _showTimeService.GetByAuditoriumAsync(auditoriumId, date);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ShowTimeDTO>> Create([FromBody] ShowTimeDTO dto)
        {
            var result = await _showTimeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ShowTimeDTO>> Update(int id, [FromBody] ShowTimeDTO dto)
        {
            var result = await _showTimeService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _showTimeService.DeleteAsync(id);
            return NoContent();
        }
    }
}