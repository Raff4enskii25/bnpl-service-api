using Bnpl.Api.Data;
using Bnpl.Api.Dto;
using Bnpl.Api.Exceptions;
using Bnpl.Domain.Entities;
using Bnpl.Domain.Validation;
using Microsoft.EntityFrameworkCore;

namespace Bnpl.Api.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _dbContext;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(AppDbContext dbContext, TimeProvider timeProvider, ILogger<CustomerService> logger)
        {
            _dbContext = dbContext;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            string email = EmailNormalization.Normalize(request.Email!);

            if (await _dbContext.Customers.AnyAsync(c => c.Email == email, cancellationToken))
                throw new DuplicateNameException(email);

            var newCustomer = new Customer(request.Name!,
                email,
                _timeProvider.GetUtcNow()
            );

            _dbContext.Customers.Add(newCustomer);
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation($"A new customer with id = {newCustomer.Id} was created.");

            return MapToResponse(newCustomer);
        }

        public async Task<CustomerResponse> GetCustomerByIdAsync(int id, CancellationToken cancellationToken)
        {
            var customer = await _dbContext.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (customer is null)
                throw new ResourceNotFoundException(nameof(Customer), id);

            return MapToResponse(customer);
        }

        private static CustomerResponse MapToResponse(Customer customer)
        {
            return new CustomerResponse(customer.Id, customer.Name, customer.Email, customer.CreatedAt);
        }
    }
}