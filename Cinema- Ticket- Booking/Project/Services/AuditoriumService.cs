using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.DTOs;
using Project.Exceptions;
using Project.Models;
using Project.Repository;
using Project.Services.Interfaces;

namespace Project.Services
{
    public class AuditoriumService : IAuditoriumService
    {
        private readonly IRepository<Auditorium> _auditoriumRepository;
        private readonly IRepository<ShowTime> _showTimeRepository;
        private readonly IMapper _mapper;

        public AuditoriumService(IRepository<Auditorium> auditoriumRepository, IRepository<ShowTime> showTimeRepository, IMapper mapper)
        {
            _auditoriumRepository = auditoriumRepository;
            _showTimeRepository = showTimeRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuditoriumDTO>> GetAllAsync()
        {
            var auditoriums = await _auditoriumRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AuditoriumDTO>>(auditoriums);
        }

        public async Task<AuditoriumDTO> GetByIdAsync(int id)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);
            if (auditorium == null)
                throw new AuditoriumNotFoundException();

            return _mapper.Map<AuditoriumDTO>(auditorium);
        }

        public async Task<AuditoriumDTO> CreateAsync(AuditoriumDTO dto)
        {
            var auditorium = _mapper.Map<Auditorium>(dto);
            var created = await _auditoriumRepository.AddAsync(auditorium);

            return _mapper.Map<AuditoriumDTO>(created);
        }

        public async Task<AuditoriumDTO> UpdateAsync(int id, AuditoriumDTO dto)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);
            if (auditorium == null)
                throw new AuditoriumNotFoundException();

            auditorium.RoomNumber = dto.RoomNumber;
            auditorium.Capacity = dto.Capacity;
            auditorium.Available = dto.Available;
            auditorium.UpdatedAt = DateTime.Now;

            var updated = await _auditoriumRepository.UpdateAsync(auditorium);
            return _mapper.Map<AuditoriumDTO>(updated);
        }

        public async Task DeleteAsync(int id)
        {
            var auditorium = await _auditoriumRepository.GetByIdAsync(id);
            if (auditorium == null)
                throw new AuditoriumNotFoundException();

            var hasShowTimes = await _showTimeRepository.Query()
                .AnyAsync(st => st.AuidtoriumID == id);

            if (hasShowTimes)
                throw new AuditoriumHasActiveShowTimesException();

            await _auditoriumRepository.DeleteAsync(id);
        }
    }
}