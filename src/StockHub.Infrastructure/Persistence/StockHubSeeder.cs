using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Infrastructure.Persistence;

/// <summary>
/// Dữ liệu demo cho môi trường Development. Chạy nhiều lần không tạo trùng.
/// Chưa tạo tài khoản: chờ chọn password hasher ở mục 2.15.
/// </summary>
public static class StockHubSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var db = services.GetRequiredService<StockHubDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        // Role, danh mục và tồn kho cùng thành công hoặc cùng rollback.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        foreach (var role in Enum.GetValues<UserRole>())
        {
            var name = UserRoleNames.GetName(role);

            if (!await roles.RoleExistsAsync(name))
            {
                var result = await roles.CreateAsync(new IdentityRole<Guid>(name) { Id = Guid.NewGuid() });

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Cannot create role {name}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        var electronics = await GetOrAddCategoryAsync(db, "Thiết bị điện tử", ct);
        var stationery = await GetOrAddCategoryAsync(db, "Văn phòng phẩm", ct);

        Product[] products =
        [
            await GetOrAddProductAsync(db, "DT-CHUOT", "Chuột không dây", electronics.Id, "Cái", ct),
            await GetOrAddProductAsync(db, "DT-BANPHIM", "Bàn phím cơ", electronics.Id, "Cái", ct),
            await GetOrAddProductAsync(db, "VPP-GIAYA4", "Giấy A4", stationery.Id, "Ram", ct),
            await GetOrAddProductAsync(db, "VPP-BUTBI", "Bút bi xanh", stationery.Id, "Hộp", ct)
        ];

        Warehouse[] warehouses =
        [
            await GetOrAddWarehouseAsync(db, "KHO-CL", "Kho Cao Lãnh", "Cao Lãnh, Đồng Tháp", ct),
            await GetOrAddWarehouseAsync(db, "KHO-SD", "Kho Sa Đéc", "Sa Đéc, Đồng Tháp", ct)
        ];

        foreach (var warehouse in warehouses)
        {
            foreach (var product in products)
            {
                var exists = await db.Inventories.AnyAsync(
                    x => x.WarehouseId == warehouse.Id && x.ProductId == product.Id, ct);

                if (!exists)
                {
                    // Tồn đầu kỳ giả lập. Dòng đã có thì giữ nguyên số lượng.
                    var inventory = new Inventory(warehouse.Id, product.Id);
                    inventory.Increase(100m);
                    db.Inventories.Add(inventory);
                }
            }
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    private static async Task<Category> GetOrAddCategoryAsync(
        StockHubDbContext db, string name, CancellationToken ct)
    {
        var category = await db.Categories.FirstOrDefaultAsync(x => x.Name == name, ct);

        if (category is null)
        {
            category = new Category(name);
            db.Categories.Add(category);
        }

        return category;
    }

    private static async Task<Product> GetOrAddProductAsync(
        StockHubDbContext db, string sku, string name, Guid categoryId, string unit, CancellationToken ct)
    {
        var product = await db.Products.FirstOrDefaultAsync(x => x.SKU == sku, ct);

        if (product is null)
        {
            product = new Product(sku, name, categoryId, unit);
            db.Products.Add(product);
        }

        return product;
    }

    private static async Task<Warehouse> GetOrAddWarehouseAsync(
        StockHubDbContext db, string code, string name, string address, CancellationToken ct)
    {
        var warehouse = await db.Warehouses.FirstOrDefaultAsync(x => x.Code == code, ct);

        if (warehouse is null)
        {
            warehouse = new Warehouse(code, name, address);
            db.Warehouses.Add(warehouse);
        }

        return warehouse;
    }
}
