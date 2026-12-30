namespace StockHub.Application.Common;

/// <summary>Lỗi tầng ứng dụng. API sẽ ánh xạ sang ProblemDetails.</summary>
public abstract class AppException(string errorCode, string message) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}

/// <summary>HTTP 400.</summary>
public sealed class ValidationException(string message)
    : AppException("VALIDATION_FAILED", message);

/// <summary>HTTP 403.</summary>
public sealed class ForbiddenException(string message = "You are not allowed to perform this action.")
    : AppException("FORBIDDEN", message);

/// <summary>HTTP 404.</summary>
public sealed class NotFoundException(string resource)
    : AppException("NOT_FOUND", $"{resource} was not found.");

/// <summary>HTTP 409.</summary>
public sealed class ConflictException(string errorCode, string message)
    : AppException(errorCode, message);
