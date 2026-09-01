using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Project.DTOs;
using Project.Exceptions;
using Project.Models;
using Project.Models.Filters;
using Project.Models.Pagination;
using Project.Repository;
using Project.Services.Interfaces;
using static System.Net.WebRequestMethods;

namespace Project.Services
{
    public class MovieService : IMovieService
    {
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<ShowTime> _showTimeRepository;
        private readonly IMapper _mapper;
       
        public MovieService(IRepository<Movie> movieRepository, IRepository<ShowTime> showTimeRepository,IMapper mapper)
        {
            _movieRepository = movieRepository;
            _showTimeRepository = showTimeRepository;
            _mapper = mapper;
        }

        public async Task<Movie> CreateAsync(MovieRequestDTO movieRequest)
        {
            var exists = await _movieRepository.Query()
                    .AnyAsync(m => m.Name != null && m.Name.ToLower() == movieRequest.Name.ToLower());
            if (exists) throw new MovieAlreadyExistsException();
            var movie = _mapper.Map<Movie>(movieRequest);
            var createMovie = await _movieRepository.AddAsync(movie);
            return _mapper.Map<Movie>(createMovie);

        }

        public async Task DeleteAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null) throw new MovieNotFoundException();

            var hasShowTime = await _showTimeRepository.Query().AnyAsync(st => st.MovieID == id);
            if (hasShowTime) throw new MovieHasActiveShowTimesException();

            await _movieRepository.DeleteAsync(id);
        }

        public async Task<PagedResult<Movie>> GetAllAsync(MovieFilter movieFilter)
        {

            var query = _movieRepository.Query();

            if (!string.IsNullOrWhiteSpace(movieFilter.Name))
            {

                query = query.Where(m => m.Name != null &&
                    m.Name.ToLower().Contains(movieFilter.Name.ToLower()));

            }
            if (!string.IsNullOrWhiteSpace(movieFilter.Gerne))
            {

                query = query.Where(m => m.Genre != null &&
                    m.Genre.ToLower().Contains(movieFilter.Gerne.ToLower()));

            }


            bool descending = string.Equals(movieFilter.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            query = movieFilter.Sortby?.ToLower() switch
            {
                "releasedate" => descending
                    ? query.OrderByDescending(m => m.ReleaseDate)
                    : query.OrderBy(m => m.ReleaseDate),
                "name" => descending
                    ? query.OrderByDescending(m => m.Name)
                    : query.OrderBy(m => m.Name),
                _ => query.OrderBy(m => m.Id)
            };

            var totalCount = await query.CountAsync();


            var items = await query
             .Skip((movieFilter.Page - 1) * movieFilter.PageSize)
             .Take(movieFilter.PageSize)
             .ToListAsync();

            return new PagedResult<Movie>
            {
                Items = _mapper.Map<IEnumerable<Movie>>(items) ,
                Page = movieFilter.Page,
                PageSize = movieFilter.PageSize,
                TotalCount = totalCount
            };
        }




        public async Task<Movie> GetByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null) throw new MovieNotFoundException();

            return movie;
        }

       

        public async Task<Movie> UpdateAsync(int id, MovieRequestDTO movieRequest)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie == null) throw new MovieNotFoundException();

            var duplicateExists = await _movieRepository.Query()
                .AnyAsync(m => m.Id != id && m.Name != null && m.Name.ToLower() == movieRequest.Name!.ToLower());
            if (duplicateExists) throw new MovieAlreadyExistsException();

            _mapper.Map(movieRequest, movie);
            movie.UpdatedAt = DateTime.Now;

            return await _movieRepository.UpdateAsync(movie);


        }

       
    }
}
