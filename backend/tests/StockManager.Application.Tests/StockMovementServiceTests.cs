using Moq;
using StockManager.Application.Contracts.StockMovements;
using StockManager.Application.Interfaces;
using StockManager.Application.Services;
using StockManager.Domain.Entities;
using StockManager.Domain.Enums;
using StockManager.Domain.Exceptions;
using StockManager.Domain.Repositories;
using Xunit;

namespace StockManager.Application.Tests;

public sealed class StockMovementServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenProductNotFound_ShouldThrowDomainException()
    {
        var productRepo = new Mock<IProductRepository>(MockBehavior.Strict);
        var movementRepo = new Mock<IStockMovementRepository>(MockBehavior.Strict);
        var users = new Mock<IUserDisplayNameProvider>(MockBehavior.Strict);

        productRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var service = new StockMovementService(productRepo.Object, movementRepo.Object, users.Object);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateAsync(
                new CreateStockMovementRequest(Guid.NewGuid(), StockMovementType.Entry, 1, "x"),
                "user-1",
                CancellationToken.None));

        Assert.Equal("Produto não encontrado.", ex.Message);
        productRepo.VerifyAll();
    }

    [Fact]
    public async Task CreateAsync_WhenExitWithInsufficientStock_ShouldThrowDomainException()
    {
        var productRepo = new Mock<IProductRepository>(MockBehavior.Strict);
        var movementRepo = new Mock<IStockMovementRepository>(MockBehavior.Strict);
        var users = new Mock<IUserDisplayNameProvider>(MockBehavior.Strict);

        var product = new Product("Produto", "PRD-001", null, 1m);

        productRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(product);

        var service = new StockMovementService(productRepo.Object, movementRepo.Object, users.Object);

        var ex = await Assert.ThrowsAsync<DomainException>(() =>
            service.CreateAsync(
                new CreateStockMovementRequest(product.Id, StockMovementType.Exit, 1, "x"),
                "user-1",
                CancellationToken.None));

        Assert.Equal("Saldo insuficiente para realizar a saída de estoque.", ex.Message);
        productRepo.VerifyAll();
    }

    [Fact]
    public async Task CreateAsync_WhenEntry_ShouldIncreaseStock_AndPersistMovement()
    {
        var productRepo = new Mock<IProductRepository>(MockBehavior.Strict);
        var movementRepo = new Mock<IStockMovementRepository>(MockBehavior.Strict);
        var users = new Mock<IUserDisplayNameProvider>(MockBehavior.Strict);

        var product = new Product("Produto", "PRD-001", null, 1m);

        productRepo.Setup(x => x.GetByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
        movementRepo.Setup(x => x.AddAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        movementRepo.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        users.Setup(x => x.GetDisplayNameByIdAsync("user-1", It.IsAny<CancellationToken>())).ReturnsAsync("Rodrigo");

        var service = new StockMovementService(productRepo.Object, movementRepo.Object, users.Object);
        var response = await service.CreateAsync(
            new CreateStockMovementRequest(product.Id, StockMovementType.Entry, 3, "Compra"),
            "user-1",
            CancellationToken.None);

        Assert.Equal(3, product.QuantityInStock);
        Assert.Equal("Rodrigo", response.PerformedBy);
        Assert.Equal(StockMovementType.Entry, response.Type);

        movementRepo.Verify(x => x.AddAsync(It.IsAny<StockMovement>(), It.IsAny<CancellationToken>()), Times.Once);
        movementRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        productRepo.VerifyAll();
        movementRepo.VerifyAll();
        users.VerifyAll();
    }
}