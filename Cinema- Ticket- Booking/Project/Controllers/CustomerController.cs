using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Services.Interfaces;

namespace Project.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll()
        {
            var result = await _customerService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDTO>> GetById(int id)
        {
            var result = await _customerService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create([FromBody] CustomerDTO dto)
        {
            var result = await _customerService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

     
        [HttpGet("{id:int}/bookings")]
        public async Task<ActionResult<IEnumerable<BookingDTO>>> GetBookings(int id)
        {
            var result = await _customerService.GetBookingsForCustomerAsync(id);
            return Ok(result);
        }
    }
}