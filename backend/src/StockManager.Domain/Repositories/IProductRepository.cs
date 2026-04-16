using StockManager.Domain.Entities;

namespace StockManager.Domain.Repositories;

public interface IProductRepository
{
    Task<bool> ExistsBySkuAsync(string sku, Guid? ignoreId, CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> ListAsync(CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
