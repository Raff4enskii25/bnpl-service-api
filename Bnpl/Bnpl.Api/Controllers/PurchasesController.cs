using Bnpl.Api.Dto;
using Bnpl.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bnpl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchasesController : ControllerBase
    {
        private readonly PurchaseService _purchaseService;

        public PurchasesController(PurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseResponse>> CreatePurchase([FromBody] CreatePurchaseRequest request, CancellationToken cancellationToken)
        {
            var purchase = await _purchaseService.CreatePurchaseAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetPurchaseById), new { id = purchase.Id }, purchase);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<PurchaseResponse>> GetPurchaseById(int id, CancellationToken cancellationToken)
        {
            var purchase = await _purchaseService.GetPurchaseByIdAsync(id, cancellationToken);
            return Ok(purchase);
        }
    }
}