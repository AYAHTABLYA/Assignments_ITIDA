using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.DTOs;
using Project.Exceptions;
using Project.Models;
using Project.Repository;
using Project.Services.Interfaces;

namespace Project.Services
{
    public class ShowTimeService : IShowTimeService
    {
        private readonly IRepository<ShowTime> _showTimeRepository;
        private readonly IRepository<Movie> _movieRepository;
        private readonly IRepository<Auditorium> _auditoriumRepository;
        private readonly IMapper _mapper;

        public ShowTimeService(
            IRepository<ShowTime> showTimeRepository,
            IRepository<Movie> movieRepository,
            IRepository<Auditorium> auditoriumRepository,
            IMapper mapper)
        {
            _showTimeRepository = showTimeRepository;
            _movieRepository = movieRepository;
            _auditoriumRepository = auditoriumRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ShowTimeDTO>> GetAllAsync()
        {
            var showTimes = await _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ShowTimeDTO>>(showTimes);
        }

        public async Task<ShowTimeDTO> GetByIdAsync(int id)
        {
            var showTime = await _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .FirstOrDefaultAsync(st => st.Id == id);

            if (showTime == null)
                throw new ShowTimeNotFoundException();

            return _mapper.Map<ShowTimeDTO>(showTime);
        }

        public async Task<IEnumerable<ShowTimeDTO>> GetByAuditoriumAsync(int auditoriumId, DateTime? date)
        {
            var auditoriumExists = await _auditoriumRepository.GetByIdAsync(auditoriumId);
            if (auditoriumExists == null)
                throw new AuditoriumNotFoundException();

            var query = _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .Where(st => st.AuidtoriumID == auditoriumId);

            if (date.HasValue)
            {
                query = query.Where(st => st.Time.Date == date.Value.Date);
            }

            var showTimes = await query.ToListAsync();
            return _mapper.Map<IEnumerable<ShowTimeDTO>>(showTimes);
        }

        public async Task<ShowTimeDTO> CreateAsync(ShowTimeDTO dto)
        {
            var movie = await _movieRepository.GetByIdAsync(dto.MovieId);
            if (movie == null)
                throw new MovieNotFoundException();

            if (!movie.AvailableInCinema)
                throw new InvalidBookingExceptioncs();

            var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);
            if (auditorium == null)
                throw new AuditoriumNotFoundException();

            var showTime = _mapper.Map<ShowTime>(dto);
            showTime.Movie = movie;
            showTime.Auditorium = auditorium;
            showTime.Bookings = new List<Booking>();

            var created = await _showTimeRepository.AddAsync(showTime);

            var result = await _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .FirstAsync(st => st.Id == created.Id);

            return _mapper.Map<ShowTimeDTO>(result);
        }

        public async Task<ShowTimeDTO> UpdateAsync(int id, ShowTimeDTO dto)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);
            if (showTime == null)
                throw new ShowTimeNotFoundException();

            var movie = await _movieRepository.GetByIdAsync(dto.MovieId);
            if (movie == null)
                throw new MovieNotFoundException();

            var auditorium = await _auditoriumRepository.GetByIdAsync(dto.AuditoriumId);
            if (auditorium == null)
                throw new AuditoriumNotFoundException();

            showTime.Time = dto.Time;
            showTime.MovieID = dto.MovieId;
            showTime.AuidtoriumID = dto.AuditoriumId;
            showTime.UpdatedAt = DateTime.Now;

            var updated = await _showTimeRepository.UpdateAsync(showTime);

            var result = await _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .FirstAsync(st => st.Id == updated.Id);

            return _mapper.Map<ShowTimeDTO>(result);
        }

        public async Task DeleteAsync(int id)
        {
            var showTime = await _showTimeRepository.GetByIdAsync(id);
            if (showTime == null)
                throw new ShowTimeNotFoundException();

            await _showTimeRepository.DeleteAsync(id);
        }
    }
}