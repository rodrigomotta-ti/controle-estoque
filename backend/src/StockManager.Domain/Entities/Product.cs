using StockManager.Domain.Exceptions;

namespace StockManager.Domain.Entities;

public sealed class Product : BaseEntity
{
    private Product()
    {
    }

    public Product(string name, string sku, string? description, decimal unitPrice)
    {
        SetName(name);
        SetSku(sku);
        SetDescription(description);
        SetUnitPrice(unitPrice);
        IsActive = true;
    }

    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int QuantityInStock { get; private set; }
    public bool IsActive { get; private set; }

    public void UpdateDetails(string name, string sku, string? description, decimal unitPrice, bool isActive)
    {
        SetName(name);
        SetSku(sku);
        SetDescription(description);
        SetUnitPrice(unitPrice);
        IsActive = isActive;
        Touch();
    }

    public void IncreaseStock(int quantity)
    {
        ValidateQuantity(quantity);
        QuantityInStock += quantity;
        Touch();
    }

    public void DecreaseStock(int quantity)
    {
        ValidateQuantity(quantity);

        if (QuantityInStock < quantity)
        {
            throw new DomainException("Saldo insuficiente para realizar a saída de estoque.");
        }

        QuantityInStock -= quantity;
        Touch();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("O nome do produto é obrigatório.");
        }

        Name = name.Trim();
    }

    private void SetSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("O SKU do produto é obrigatório.");
        }

        Sku = sku.Trim().ToUpperInvariant();
    }

    private void SetDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private void SetUnitPrice(decimal unitPrice)
    {
        if (unitPrice < 0)
        {
            throw new DomainException("O preço unitário não pode ser negativo.");
        }

        UnitPrice = Math.Round(unitPrice, 2);
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("A quantidade deve ser maior que zero.");
        }
    }
}
