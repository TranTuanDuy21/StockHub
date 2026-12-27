using System;
using StockHub.Domain.Common;

namespace StockHub.Domain.Entities;

public class Product : BaseEntity
{
    public string SKU { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public Guid CategoryId { get; private set; }

    public string Unit { get; private set; } = string.Empty;

    private Product()
    {
    }

    public Product(
        string sku,
        string name,
        Guid categoryId,
        string unit)
    {
        SetDetails(sku, name, categoryId, unit);
    }

    public void Update(
        string sku,
        string name,
        Guid categoryId,
        string unit)
    {
        SetDetails(sku, name, categoryId, unit);

        MarkUpdated();
    }

    private void SetDetails(
        string sku,
        string name,
        Guid categoryId,
        string unit)
    {
        var validSku = ValidateText(sku, nameof(sku), 50);

        var validName = ValidateText(name, nameof(name), 200);

        var validUnit = ValidateText(unit, nameof(unit), 50);

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID is required.",
                nameof(categoryId));
        }

        SKU = validSku;
        Name = validName;
        CategoryId = categoryId;
        Unit = validUnit;
    }

    private static string ValidateText(
        string value,
        string parameterName,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                $"{parameterName} is required.",
                parameterName);
        }

        value = value.Trim();

        if (value.Length > maxLength)
        {
            throw new ArgumentException(
                $"{parameterName} cannot exceed {maxLength} characters.",
                parameterName);
        }

        return value;
    }
}