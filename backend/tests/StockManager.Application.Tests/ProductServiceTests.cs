using Moq;
using StockManager.Application.Contracts.Products;
using StockManager.Application.Services;
using StockManager.Domain.Entities;
using StockManager.Domain.Exceptions;
using StockManager.Domain.Repositories;
using Xunit;

namespace StockManager.Application.Tests;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenSkuAlreadyExists_ShouldThrowDomainException()
    {
        var repo = new Mock<IProductRepository>(MockBehavior.Strict);
        repo.Setup(x => x.ExistsBySkuAsync("PRD-001", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ProductService(repo.Object);

        var productRequest = new ProductRequest("Mouse", "PRD-001", null, 10m, true);

        var ex = await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(productRequest, CancellationToken.None));

        Assert.Equal("Já existe um produto com este SKU.", ex.Message);
        repo.VerifyAll();
    }

    [Fact]
    public async Task CreateAsync_WhenValid_ShouldPersistAndReturnResponse()
    {
        var repo = new Mock<IProductRepository>(MockBehavior.Strict);
        repo.Setup(x => x.ExistsBySkuAsync("PRD-001", null, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        repo.Setup(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        repo.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var service = new ProductService(repo.Object);

        var productRequest = new ProductRequest("Mouse", "prd-001", "desc", 10.239m, true);
        var response = await service.CreateAsync(productRequest, CancellationToken.None);

        Assert.Equal("PRD-001", response.Sku);
        Assert.Equal("Mouse", response.Name);
        Assert.Equal(10.24m, response.UnitPrice);

        repo.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        repo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        repo.VerifyAll();
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ShouldThrowDomainException()
    {
        var repo = new Mock<IProductRepository>(MockBehavior.Strict);
        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);

        var service = new ProductService(repo.Object);

        var productRequest = new ProductRequest("A", "B", null, 1m, true);
        var ex = await Assert.ThrowsAsync<DomainException>(() => service.UpdateAsync(Guid.NewGuid(), productRequest, CancellationToken.None));

        Assert.Equal("Produto não encontrado.", ex.Message);
        repo.VerifyAll();
    }

    [Fact]
    public async Task UpdateAsync_WhenSkuBelongsToOther_ShouldThrowDomainException()
    {
        var repo = new Mock<IProductRepository>(MockBehavior.Strict);
        var product = new Product("Produto", "PRD-001", null, 1m);

        repo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(product);
        repo.Setup(x => x.ExistsBySkuAsync("PRD-002", It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = new ProductService(repo.Object);

        var productRequest = new ProductRequest("Produto", "PRD-002", null, 1m, true);
        var ex = await Assert.ThrowsAsync<DomainException>(() => service.UpdateAsync(Guid.NewGuid(), productRequest, CancellationToken.None));

        Assert.Equal("Já existe um produto com este SKU.", ex.Message);
        repo.VerifyAll();
    }
}