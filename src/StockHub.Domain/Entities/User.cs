using System;
using StockHub.Domain.Common;

namespace StockHub.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }

    private User()
    {
    }

    public User(string fullName)
    {
        FullName = ValidateFullName(fullName);
        IsActive = true;
    }

    public void UpdateFullName(string fullName)
    {
        FullName = ValidateFullName(fullName);

        MarkUpdated();
    }

    public void Activate()
    {
        if (IsActive)
        {
            return;
        }

        IsActive = true;

        MarkUpdated();
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;

        MarkUpdated();
    }

    private static string ValidateFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException(
                "Full name is required.",
                nameof(fullName));
        }

        fullName = fullName.Trim();

        if (fullName.Length > 150)
        {
            throw new ArgumentException(
                "Full name cannot exceed 150 characters.",
                nameof(fullName));
        }

        return fullName;
    }
}