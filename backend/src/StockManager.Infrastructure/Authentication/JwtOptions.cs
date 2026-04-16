namespace StockManager.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "StockManager";
    public string Audience { get; set; } = "StockManager.Frontend";
    public string SecretKey { get; set; } = "CHANGE_THIS_SECRET_KEY_WITH_AT_LEAST_32_CHARS";
    public int ExpiresInMinutes { get; set; } = 120;
}
