using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Project.DTOs;
using Project.Exceptions;
using Project.Models;
using Project.Repository;
using Project.Services.Interfaces;

namespace Project.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IMapper _mapper;

        public CustomerService(IRepository<Customer> customerRepository, IRepository<Booking> bookingRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);
        }

        public async Task<CustomerDTO> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
                throw new CustomerNotFoundException();

            return _mapper.Map<CustomerDTO>(customer);
        }

        public async Task<CustomerDTO> CreateAsync(CustomerDTO dto)
        {
            var customer = _mapper.Map<Customer>(dto);
            var created = await _customerRepository.AddAsync(customer);

            return _mapper.Map<CustomerDTO>(created);
        }

        public async Task<CustomerDTO> GetOrCreateAsync(CustomerDTO dto)
        {
            var existing = await _customerRepository.Query()
                .FirstOrDefaultAsync(c => c.Email != null && c.Email.ToLower() == dto.Email.ToLower());

            if (existing != null)
                return _mapper.Map<CustomerDTO>(existing);

            return await CreateAsync(dto);
        }

        public async Task<IEnumerable<BookingDTO>> GetBookingsForCustomerAsync(int customerId)
        {
            var customerExists = await _customerRepository.GetByIdAsync(customerId);
            if (customerExists == null)
                throw new CustomerNotFoundException();

            var bookings = await _bookingRepository.Query()
                .Include(b => b.Customer)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Auditorium)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingDTO>>(bookings);
        }
    }
}