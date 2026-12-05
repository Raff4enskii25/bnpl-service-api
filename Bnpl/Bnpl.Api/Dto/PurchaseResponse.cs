namespace Bnpl.Api.Dto
{
    public record PurchaseResponse(int Id, int CustomerId, decimal Amount, string Description, DateTimeOffset CreatedAt);
}
