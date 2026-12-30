namespace StockHub.Infrastructure.Identity;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "StockHub";
    public string Audience { get; set; } = "StockHub.Client";

    /// <summary>Base64 của ít nhất 32 byte ngẫu nhiên. Chỉ lưu trong User Secrets hoặc secret store.</summary>
    public string Key { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public byte[] GetKeyBytes()
    {
        byte[] bytes;

        try
        {
            bytes = Convert.FromBase64String(Key);
        }
        catch (FormatException)
        {
            bytes = [];
        }

        return bytes.Length >= 32
            ? bytes
            : throw new InvalidOperationException("Jwt:Key is missing or too short.");
    }
}
