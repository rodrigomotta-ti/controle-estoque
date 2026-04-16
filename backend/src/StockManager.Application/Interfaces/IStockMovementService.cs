using StockManager.Application.Contracts.StockMovements;

namespace StockManager.Application.Interfaces;

public interface IStockMovementService
{
    Task<StockMovementResponse> CreateAsync(CreateStockMovementRequest request, string performedByUserId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<StockMovementResponse>> ListAsync(CancellationToken cancellationToken);
    Task<StockMovementResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
