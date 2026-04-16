using StockManager.Domain.Enums;

namespace StockManager.Application.Contracts.StockMovements;

public sealed record CreateStockMovementRequest(
    Guid ProductId,
    StockMovementType Type,
    int Quantity,
    string? Reason);
