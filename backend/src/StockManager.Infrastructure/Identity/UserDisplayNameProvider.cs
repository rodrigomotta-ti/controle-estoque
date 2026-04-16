using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StockManager.Application.Interfaces;

namespace StockManager.Infrastructure.Identity;

public sealed class UserDisplayNameProvider(UserManager<ApplicationUser> userManager) : IUserDisplayNameProvider
{
    public async Task<string?> GetDisplayNameByIdAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        return user?.FullName;
    }

    public async Task<IReadOnlyDictionary<string, string>> GetAllDisplayNamesByIdAsync(CancellationToken cancellationToken)
    {
        return await userManager.Users
            .AsNoTracking()
            .Select(x => new { x.Id, x.FullName })
            .ToDictionaryAsync(x => x.Id, x => x.FullName, cancellationToken);
    }
}

