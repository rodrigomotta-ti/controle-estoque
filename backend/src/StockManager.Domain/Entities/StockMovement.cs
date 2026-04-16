using StockManager.Domain.Enums;
using StockManager.Domain.Exceptions;

namespace StockManager.Domain.Entities;

public sealed class StockMovement : BaseEntity
{
    private StockMovement()
    {
    }

    public StockMovement(Guid productId, StockMovementType type, int quantity, string? reason, string performedByUserId)
    {
        if (productId == Guid.Empty)
        {
            throw new DomainException("Produto inválido para movimentação.");
        }

        if (quantity <= 0)
        {
            throw new DomainException("A quantidade da movimentação deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(performedByUserId))
        {
            throw new DomainException("Usuário responsável pela movimentação é obrigatório.");
        }

        ProductId = productId;
        Type = type;
        Quantity = quantity;
        Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        PerformedByUserId = performedByUserId;
        OccurredAtUtc = DateTime.UtcNow;
    }

    public Guid ProductId { get; private set; }
    public StockMovementType Type { get; private set; }
    public int Quantity { get; private set; }
    public string? Reason { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public string PerformedByUserId { get; private set; } = string.Empty;
    public Product? Product { get; private set; }
}
