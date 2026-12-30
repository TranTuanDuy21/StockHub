using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace StockHub.Infrastructure.Identity;

/// <summary>Định dạng lưu: argon2id$v=1$m=19456,t=2,p=1$salt$hash</summary>
public sealed class Argon2PasswordHasher : IPasswordHasher<AppUser>
{
    private const int MemoryKb = 19456;
    private const int Iterations = 2;
    private const int Parallelism = 1;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public string HashPassword(AppUser user, string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Compute(password, salt, MemoryKb, Iterations, Parallelism);

        return $"argon2id$v=1$m={MemoryKb},t={Iterations},p={Parallelism}" +
            $"${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public PasswordVerificationResult VerifyHashedPassword(
        AppUser user, string hashedPassword, string providedPassword)
    {
        var parts = hashedPassword.Split('$');

        if (parts is not ["argon2id", "v=1", _, _, _]
            || !TryParseParameters(parts[2], out var memory, out var iterations, out var parallelism))
        {
            return PasswordVerificationResult.Failed;
        }

        byte[] salt, expected;

        try
        {
            salt = Convert.FromBase64String(parts[3]);
            expected = Convert.FromBase64String(parts[4]);
        }
        catch (FormatException)
        {
            return PasswordVerificationResult.Failed;
        }

        if (salt.Length != SaltSize || expected.Length != HashSize)
        {
            return PasswordVerificationResult.Failed;
        }

        var actual = Compute(providedPassword, salt, memory, iterations, parallelism);

        if (!CryptographicOperations.FixedTimeEquals(actual, expected))
        {
            return PasswordVerificationResult.Failed;
        }

        return memory == MemoryKb && iterations == Iterations && parallelism == Parallelism
            ? PasswordVerificationResult.Success
            : PasswordVerificationResult.SuccessRehashNeeded;
    }

    private static bool TryParseParameters(string text, out int memory, out int iterations, out int parallelism)
    {
        memory = iterations = parallelism = 0;
        var values = text.Split(',');

        // Giới hạn trên để một chuỗi hash bất thường không làm cạn tài nguyên.
        return values.Length == 3
            && Read(values[0], "m=", 262144, out memory)
            && Read(values[1], "t=", 10, out iterations)
            && Read(values[2], "p=", 8, out parallelism)
            && memory >= 8 * parallelism;

        static bool Read(string value, string prefix, int max, out int number)
        {
            number = 0;

            return value.StartsWith(prefix, StringComparison.Ordinal)
                && int.TryParse(value.AsSpan(prefix.Length), out number)
                && number >= 1 && number <= max;
        }
    }

    private static byte[] Compute(string password, byte[] salt, int memory, int iterations, int parallelism)
    {
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            MemorySize = memory,
            Iterations = iterations,
            DegreeOfParallelism = parallelism
        };

        return argon2.GetBytes(HashSize);
    }
}
