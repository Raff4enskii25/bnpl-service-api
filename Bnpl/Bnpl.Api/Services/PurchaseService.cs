using Bnpl.Api.Data;
using Bnpl.Api.Dto;
using Bnpl.Api.Exceptions;
using Bnpl.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bnpl.Api.Services
{
    public class PurchaseService
    {
        private readonly AppDbContext _dbContext;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<PurchaseService> _logger;

        public PurchaseService(AppDbContext dbContext, TimeProvider timeProvider, ILogger<PurchaseService> logger)
        {
            _dbContext = dbContext;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task<PurchaseResponse> CreatePurchaseAsync(CreatePurchaseRequest request, CancellationToken cancellationToken)
        {
            if (!await _dbContext.Customers.AnyAsync(c => c.Id == request.CustomerId, cancellationToken))
                throw new ResourceNotFoundException(nameof(Customer), request.CustomerId!.Value);

            var newPurchase = new Purchase(request.CustomerId!.Value, request.Amount!.Value, request.Description, _timeProvider.GetUtcNow());
            _dbContext.Purchases.Add(newPurchase);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation($"A new purchase with id = {newPurchase.Id} for customer with id = {newPurchase.CustomerId} was created.");

            return MapToResponse(newPurchase);
        }

        public async Task<PurchaseResponse> GetPurchaseByIdAsync(int id, CancellationToken cancellationToken)
        {
            var purchase = await _dbContext.Purchases.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (purchase is null)
                throw new ResourceNotFoundException(nameof(Purchase), id);

            return MapToResponse(purchase);
        }

        private PurchaseResponse MapToResponse(Purchase purchase)
        {
            return new PurchaseResponse(purchase.Id, purchase.CustomerId, purchase.Amount, purchase.Description, purchase.CreatedAt);
        }
    }
}