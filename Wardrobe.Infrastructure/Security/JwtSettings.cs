namespace Wardrobe.Infrastructure.Security;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Wardrobe.API";
    public string Audience { get; set; } = "Wardrobe.Frontend";
    public int ExpirationMinutes { get; set; } = 480;
}
