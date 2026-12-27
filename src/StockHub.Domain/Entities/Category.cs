using System;
using StockHub.Domain.Common;

namespace StockHub.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    private Category()
    {
    }

    public Category(string name)
    {
        Name = ValidateName(name);
    }

    public void Rename(string name)
    {
        Name = ValidateName(name);

        MarkUpdated();
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Category name is required.",
                nameof(name));
        }

        name = name.Trim();

        if (name.Length > 100)
        {
            throw new ArgumentException(
                "Category name cannot exceed 100 characters.",
                nameof(name));
        }

        return name;
    }
}