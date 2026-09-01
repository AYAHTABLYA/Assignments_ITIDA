using Project.DTOs;
using Project.Models;
using Project.Models.Filters;
using Project.Models.Pagination;

namespace Project.Services.Interfaces
{
    public interface IMovieService
    {
        Task<PagedResult<Movie>> GetAllAsync(MovieFilter movieFilter);
        Task<Movie> GetByIdAsync(int id);
        Task<Movie> CreateAsync(MovieRequestDTO movieRequest);
        Task<Movie> UpdateAsync(int id, MovieRequestDTO movieRequest);
        Task DeleteAsync(int id);


    }
}
