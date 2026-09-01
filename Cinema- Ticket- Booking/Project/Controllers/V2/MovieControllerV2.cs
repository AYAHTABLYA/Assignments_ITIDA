using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Project.DTOs;
using Project.Models.Filters;
using Project.Models.Pagination;
using Project.Services.Interfaces;

namespace Project.Controllers.V2
{

    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/Movie")]
   

    public class MovieControllerV2 : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IMapper _mapper;
        public MovieControllerV2(IMovieService movieService, IMapper mapper)
        {

            _movieService = movieService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<ActionResult<PagedResult<MovieV2ResponseDTO>>> GetAll([FromQuery] MovieFilter movieFilter)
        {


            var result = await _movieService.GetAllAsync(movieFilter);
            var pagedDto = new PagedResult<MovieV2ResponseDTO>
            {
                Items = _mapper.Map<IEnumerable<MovieV2ResponseDTO>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };

            return Ok(pagedDto);
        }


        [HttpGet("{id:int}")]

        public async Task<ActionResult<MovieV2ResponseDTO>> GetById(int id)
        {

            var movie = await _movieService.GetByIdAsync(id);
            return Ok(_mapper.Map<MovieV2ResponseDTO>(movie));

        }

        [HttpPost]
        public async Task<ActionResult<MovieV2ResponseDTO>> Create([FromBody] MovieRequestDTO movieRequestDTO)

        {
            var movie = await _movieService.CreateAsync(movieRequestDTO);
            var result = _mapper.Map<MovieV2ResponseDTO>(movie);
            return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "2.0" }, result);

        }


        [HttpPut("{id:int}")]

        public async Task<ActionResult<MovieV2ResponseDTO>> Update(int id, [FromBody] MovieRequestDTO movieRequestDTO)
        {
            var movie = await _movieService.UpdateAsync(id, movieRequestDTO);
            return Ok(_mapper.Map<MovieV2ResponseDTO>(movie));

        }



        [HttpDelete("{id:int}")]

        public async Task<IActionResult> Delete(int id)
        {

            await _movieService.DeleteAsync(id);
            return NoContent();


        }

    }
}


