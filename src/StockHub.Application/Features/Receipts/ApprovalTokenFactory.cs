using System.Security.Cryptography;
using System.Text;

namespace StockHub.Application.Features.Receipts;

public static class ApprovalTokenFactory
{
    /// <summary>256 bit ngẫu nhiên, dạng base64url.</summary>
    public static string CreateRawToken()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>SHA-256 dạng hex 64 ký tự. Database chỉ lưu giá trị này.</summary>
    public static string Hash(string rawToken)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
}
