using System;

namespace StockHub.Domain.Enums;

public static class UserRoleNames
{
    public const string Admin =
        nameof(UserRole.Admin);

    public const string WarehouseStaff =
        nameof(UserRole.WarehouseStaff);

    public const string Accountant =
        nameof(UserRole.Accountant);

    public static string GetName(UserRole role)
    {
        return role switch
        {
            UserRole.Admin => Admin,

            UserRole.WarehouseStaff => WarehouseStaff,

            UserRole.Accountant => Accountant,

            _ => throw new ArgumentOutOfRangeException(
                nameof(role),
                role,
                "Invalid user role.")
        };
    }
}