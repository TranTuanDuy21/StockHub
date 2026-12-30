using StockHub.Application.Abstractions;
using StockHub.Domain.Enums;

namespace StockHub.Application.Common;

internal static class Guard
{
    public static void Role(ICurrentUser user, params UserRole[] allowed)
    {
        if (!allowed.Contains(user.Role))
        {
            throw new ForbiddenException();
        }
    }

    public static string Text(string? value, string field, int maxLength)
    {
        var text = value?.Trim();

        if (string.IsNullOrEmpty(text))
        {
            throw new ValidationException($"{field} is required.");
        }

        if (text.Length > maxLength)
        {
            throw new ValidationException($"{field} cannot exceed {maxLength} characters.");
        }

        return text;
    }

    /// <summary>
    /// Khớp precision của cột DB để PostgreSQL không tự làm tròn
    /// (ví dụ 0.0001 với decimal(18,3) sẽ thành 0).
    /// </summary>
    public static void Decimal(decimal value, string field, int scale, bool allowZero)
    {
        if (value < 0 || (!allowZero && value == 0))
        {
            throw new ValidationException(
                $"{field} must be {(allowZero ? "zero or greater" : "greater than zero")}.");
        }

        if (decimal.Round(value, scale) != value)
        {
            throw new ValidationException($"{field} allows at most {scale} decimal places.");
        }

        var limit = scale == 3 ? 999_999_999_999_999.999m : 9_999_999_999_999_999.99m;

        if (value > limit)
        {
            throw new ValidationException($"{field} is too large.");
        }
    }
}
