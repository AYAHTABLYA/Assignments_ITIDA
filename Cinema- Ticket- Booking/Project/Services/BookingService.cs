using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.DTOs;
using Project.Enums;
using Project.Exceptions;
using Project.Models;
using Project.Models.Filters;
using Project.Models.Pagination;
using Project.Repository;
using Project.Services.Interfaces;

namespace Project.Services
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<ShowTime> _showTimeRepository;
        private readonly IMapper _mapper;

        public BookingService(
            IRepository<Booking> bookingRepository,
            IRepository<Customer> customerRepository,
            IRepository<ShowTime> showTimeRepository,
            IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _showTimeRepository = showTimeRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<BookingDTO>> GetAllAsync(BookingFilter filter)
        {
            var query = _bookingRepository.Query()
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime).ThenInclude(st => st.Auditorium)
                .AsQueryable();

            if (filter.CustomerId > 0)
                query = query.Where(b => b.CustomerId == filter.CustomerId);

            if (filter.ShowTimeId > 0)
                query = query.Where(b => b.ShowTimeId == filter.ShowTimeId);

            if (!string.IsNullOrWhiteSpace(filter.CustomerName))
                query = query.Where(b => b.Customer.Name != null &&
                    b.Customer.Name.ToLower().Contains(filter.CustomerName.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.Status) &&
                Enum.TryParse<BookingStatus>(filter.Status, true, out var statusEnum))
            {
                query = query.Where(b => b.Status == statusEnum);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(b => b.BookingDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PagedResult<BookingDTO>
            {
                Items = _mapper.Map<IEnumerable<BookingDTO>>(items),
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<BookingDTO> GetByIdAsync(int id)
        {
            var booking = await _bookingRepository.Query()
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime).ThenInclude(st => st.Auditorium)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
                throw new BookingNotFoundException();

            return _mapper.Map<BookingDTO>(booking);
        }

        public async Task<BookingDTO> CreateAsync(BookingDTO dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new CustomerNotFoundException();

            var showTime = await _showTimeRepository.Query()
                .Include(st => st.Movie)
                .Include(st => st.Auditorium)
                .FirstOrDefaultAsync(st => st.Id == dto.ShowTimeId);
            if (showTime == null)
                throw new ShowTimeNotFoundException();

            var booking = new Booking
            {
                CustomerId = dto.CustomerId,
                ShowTimeId = dto.ShowTimeId,
                Customer = customer,
                ShowTime = showTime,
                BookingDate = DateTime.Now,
                Status = BookingStatus.Pending
            };

            var created = await _bookingRepository.AddAsync(booking);
            return _mapper.Map<BookingDTO>(created);
        }

        public async Task<BookingDTO> ConfirmAsync(int id)
        {
            var booking = await _bookingRepository.Query()
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime).ThenInclude(st => st.Auditorium)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
                throw new BookingNotFoundException();

            if (booking.Status == BookingStatus.Cancelled)
                throw new InvalidBookingExceptioncs();

            booking.Status = BookingStatus.Confirmed;
            booking.UpdatedAt = DateTime.Now;

            var updated = await _bookingRepository.UpdateAsync(booking);
            return _mapper.Map<BookingDTO>(updated);
        }

        public async Task<BookingDTO> CancelAsync(int id)
        {
            var booking = await _bookingRepository.Query()
                .Include(b => b.Customer)
                .Include(b => b.ShowTime).ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime).ThenInclude(st => st.Auditorium)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
                throw new BookingNotFoundException();

            if (booking.Status == BookingStatus.Cancelled)
                throw new InvalidBookingExceptioncs();

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = DateTime.Now;

            var updated = await _bookingRepository.UpdateAsync(booking);
            return _mapper.Map<BookingDTO>(updated);
        }
    }
}