namespace SmartHealthcare.Infrastructure.Identity;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SmartHealthcare";
    public string Audience { get; set; } = "SmartHealthcareClient";
    public int AccessTokenExpiryMinutes { get; set; } = 15;
    public int ExpiryInMinutes { get; set; } = 15;
    public int RefreshTokenExpiryDays { get; set; } = 7;
    public int ShortRefreshTokenExpiryHours { get; set; } = 24;
    public int RememberMeExpiryDays { get; set; } = 7;
}
