namespace StockManager.Application.Contracts.Auth;

public sealed record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    UserProfileResponse User);
