namespace StockManager.Application.Interfaces;

public interface IUserDisplayNameProvider
{
    Task<string?> GetDisplayNameByIdAsync(string userId, CancellationToken cancellationToken);
    Task<IReadOnlyDictionary<string, string>> GetAllDisplayNamesByIdAsync(CancellationToken cancellationToken);
}

