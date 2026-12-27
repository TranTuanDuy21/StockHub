using System;
using StockHub.Domain.Common;

namespace StockHub.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    private Warehouse()
    {
    }

    public Warehouse(
        string code,
        string name,
        string address)
    {
        SetDetails(code, name, address);
    }

    public void Update(
        string code,
        string name,
        string address)
    {
        SetDetails(code, name, address);

        MarkUpdated();
    }

    private void SetDetails(
        string code,
        string name,
        string address)
    {
        var validCode = ValidateText(
            code, nameof(code), 50);

        var validName = ValidateText(
            name, nameof(name), 200);

        var validAddress = ValidateText(
            address, nameof(address), 300);

        Code = validCode;
        Name = validName;
        Address = validAddress;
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