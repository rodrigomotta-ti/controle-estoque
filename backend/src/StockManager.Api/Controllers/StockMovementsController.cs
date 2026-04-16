using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockManager.Application.Contracts.StockMovements;
using StockManager.Application.Interfaces;
using System.Security.Claims;

namespace StockManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class StockMovementsController(
    IStockMovementService stockMovementService,
    IValidator<CreateStockMovementRequest> validator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<StockMovementResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<StockMovementResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await stockMovementService.ListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(StockMovementResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<StockMovementResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await stockMovementService.GetByIdAsync(id, cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(StockMovementResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<StockMovementResponse>> Create([FromBody] CreateStockMovementRequest request, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var response = await stockMovementService.CreateAsync(request, userId, cancellationToken);
        return CreatedAtAction(nameof(List), new { id = response.Id }, response);
    }
}
