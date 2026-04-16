using StockManager.Domain.Enums;

namespace StockManager.Application.Contracts.StockMovements;

public sealed record StockMovementResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string ProductSku,
    StockMovementType Type,
    int Quantity,
    string? Reason,
    DateTime OccurredAtUtc,
    string PerformedBy);
