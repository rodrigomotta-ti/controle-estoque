using StockManager.Application.Contracts.Products;
using StockManager.Application.Interfaces;
using StockManager.Domain.Entities;
using StockManager.Domain.Exceptions;
using StockManager.Domain.Repositories;

namespace StockManager.Application.Services;

public sealed class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken)
    {
        if (await productRepository.ExistsBySkuAsync(request.Sku, null, cancellationToken))
        {
            throw new DomainException("Já existe um produto com este SKU.");
        }

        var product = new Product(request.Name, request.Sku, request.Description, request.UnitPrice);
        if (!request.IsActive)
        {
            product.UpdateDetails(request.Name, request.Sku, request.Description, request.UnitPrice, request.IsActive);
        }

        await productRepository.AddAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        return Map(product);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Produto não encontrado.");

        if (await productRepository.ExistsBySkuAsync(request.Sku, id, cancellationToken))
        {
            throw new DomainException("Já existe um produto com este SKU.");
        }

        product.UpdateDetails(request.Name, request.Sku, request.Description, request.UnitPrice, request.IsActive);
        await productRepository.SaveChangesAsync(cancellationToken);

        return Map(product);
    }

    public async Task<IReadOnlyCollection<ProductResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var products = await productRepository.ListAsync(cancellationToken);
        return products.Select(Map).ToArray();
    }

    private static ProductResponse Map(Product product)
    {
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.Description,
            product.UnitPrice,
            product.QuantityInStock,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}

