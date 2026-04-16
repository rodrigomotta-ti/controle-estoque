namespace StockManager.Application.Contracts.Products;

public sealed record ProductRequest(
    string Name,
    string Sku,
    string? Description,
    decimal UnitPrice,
    bool IsActive);
