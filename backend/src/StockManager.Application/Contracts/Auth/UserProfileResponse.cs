namespace StockManager.Application.Contracts.Auth;

public sealed record UserProfileResponse(
    string Id,
    string FullName,
    string Email);
