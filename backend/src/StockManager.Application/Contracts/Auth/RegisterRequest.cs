namespace StockManager.Application.Contracts.Auth;

public sealed record RegisterRequest(
    string FullName,
    string Email,
    string Password);
