using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Models.Filters;
using Project.Models.Pagination;
using Project.Services.Interfaces;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

       
        [HttpGet]
        public async Task<ActionResult<PagedResult<BookingDTO>>> GetAll([FromQuery] BookingFilter filter)
        {
            var result = await _bookingService.GetAllAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookingDTO>> GetById(int id)
        {
            var result = await _bookingService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("showtime/{showTimeId:int}")]
        public async Task<ActionResult<PagedResult<BookingDTO>>> GetByShowTime(int showTimeId)
        {
            var result = await _bookingService.GetAllAsync(new BookingFilter { ShowTimeId = showTimeId, PageSize = 100 });
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<BookingDTO>> Create([FromBody] BookingDTO dto)
        {
            var result = await _bookingService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id:int}/confirm")]
        public async Task<ActionResult<BookingDTO>> Confirm(int id)
        {
            var result = await _bookingService.ConfirmAsync(id);
            return Ok(result);
        }

        [HttpPut("{id:int}/cancel")]
        public async Task<ActionResult<BookingDTO>> Cancel(int id)
        {
            var result = await _bookingService.CancelAsync(id);
            return Ok(result);
        }
    }
}