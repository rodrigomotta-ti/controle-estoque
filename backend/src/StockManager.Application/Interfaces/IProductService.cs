using StockManager.Application.Contracts.Products;

namespace StockManager.Application.Interfaces;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken);
    Task<ProductResponse> UpdateAsync(Guid id, ProductRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ProductResponse>> ListAsync(CancellationToken cancellationToken);
}
