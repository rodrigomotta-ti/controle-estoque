using StockManager.Application.Contracts.StockMovements;
using StockManager.Application.Interfaces;
using StockManager.Domain.Entities;
using StockManager.Domain.Enums;
using StockManager.Domain.Exceptions;
using StockManager.Domain.Repositories;

namespace StockManager.Application.Services;

public sealed class StockMovementService(
    IProductRepository productRepository,
    IStockMovementRepository movementRepository,
    IUserDisplayNameProvider userDisplayNameProvider) : IStockMovementService
{
    public async Task<StockMovementResponse> CreateAsync(
        CreateStockMovementRequest request,
        string performedByUserId,
        CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new DomainException("Produto não encontrado.");

        if (!product.IsActive)
        {
            throw new DomainException("Este produto está inativo e não pode ser movimentado.");
        }

        if (request.Type == StockMovementType.Entry)
        {
            product.IncreaseStock(request.Quantity);
        }
        else
        {
            product.DecreaseStock(request.Quantity);
        }

        var movement = new StockMovement(product.Id, request.Type, request.Quantity, request.Reason, performedByUserId);
        await movementRepository.AddAsync(movement, cancellationToken);
        await movementRepository.SaveChangesAsync(cancellationToken);

        var displayName = await userDisplayNameProvider.GetDisplayNameByIdAsync(performedByUserId, cancellationToken);

        return new StockMovementResponse(
            movement.Id,
            product.Id,
            product.Name,
            product.Sku,
            movement.Type,
            movement.Quantity,
            movement.Reason,
            movement.OccurredAtUtc,
            displayName ?? "Usuário");
    }

    public async Task<IReadOnlyCollection<StockMovementResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await userDisplayNameProvider.GetAllDisplayNamesByIdAsync(cancellationToken);
        var movements = await movementRepository.ListAsync(cancellationToken);

        return movements.Select(movement => new StockMovementResponse(
                movement.Id,
                movement.ProductId,
                movement.Product?.Name ?? string.Empty,
                movement.Product?.Sku ?? string.Empty,
                movement.Type,
                movement.Quantity,
                movement.Reason,
                movement.OccurredAtUtc,
                users.GetValueOrDefault(movement.PerformedByUserId, "Usuário")))
            .ToArray();
    }

    public async Task<StockMovementResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var users = await userDisplayNameProvider.GetAllDisplayNamesByIdAsync(cancellationToken);
        var movement = await movementRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Movimentação não encontrada.");

        return new StockMovementResponse(
            movement.Id,
            movement.ProductId,
            movement.Product?.Name ?? string.Empty,
            movement.Product?.Sku ?? string.Empty,
            movement.Type,
            movement.Quantity,
            movement.Reason,
            movement.OccurredAtUtc,
            users.GetValueOrDefault(movement.PerformedByUserId, "Usuário"));
    }
}

