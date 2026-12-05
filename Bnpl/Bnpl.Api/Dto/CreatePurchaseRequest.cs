using System.ComponentModel.DataAnnotations;
using Bnpl.Api.Validation;
using Bnpl.Domain.Entities;
using Bnpl.Domain.Validation;

namespace Bnpl.Api.Dto
{
    public record CreatePurchaseRequest
    {
        [Required]
        public int? CustomerId { get; init; }

        [Required]
        [AmountValidFormat]
        [MinAmount((double)Purchase.MinimumAmount)]
        [MaxAmount((double)Purchase.MaximumAmount)]
        public decimal? Amount { get; init; }

        [Required(AllowEmptyStrings = false)]
        [MaxLength(Purchase.DescriptionMaxLength)]
        public string? Description { get; init; }
    }
}
