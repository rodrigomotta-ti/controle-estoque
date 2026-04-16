using Microsoft.EntityFrameworkCore;
using StockManager.Domain.Entities;
using StockManager.Domain.Repositories;
using StockManager.Infrastructure.Data;

namespace StockManager.Infrastructure.Repositories;

public sealed class StockMovementRepository(AppDbContext context) : IStockMovementRepository
{
    public async Task AddAsync(StockMovement movement, CancellationToken cancellationToken)
    {
        await context.StockMovements.AddAsync(movement, cancellationToken);
    }

    public Task<StockMovement?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.StockMovements
            .Include(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<StockMovement>> ListAsync(CancellationToken cancellationToken)
    {
        return await context.StockMovements
            .Include(x => x.Product)
            .OrderByDescending(x => x.OccurredAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
