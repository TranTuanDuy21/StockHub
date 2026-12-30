using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Catalog;

public sealed record ProductRequest(string Sku, string Name, Guid CategoryId, string Unit);
public sealed record ProductDto(Guid Id, string Sku, string Name, Guid CategoryId, string Unit)
{
    public static ProductDto From(Product p) => new(p.Id, p.SKU, p.Name, p.CategoryId, p.Unit);
}

public sealed class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
{
    public async Task<PagedResult<ProductDto>> ListAsync(PageRequest page, CancellationToken ct = default)
        => (await products.ListAsync(page.Normalize(), ct)).Map(ProductDto.From);

    public async Task<ProductDto> GetAsync(Guid id, CancellationToken ct = default)
        => ProductDto.From(await FindAsync(id, ct));

    public async Task<ProductDto> CreateAsync(ProductRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var v = await ValidateAsync(request, null, ct);

        var product = new Product(v.Sku, v.Name, v.CategoryId, v.Unit);
        products.Add(product);
        await unitOfWork.SaveChangesAsync(ct);

        return ProductDto.From(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, ProductRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var product = await FindAsync(id, ct);
        var v = await ValidateAsync(request, id, ct);

        product.Update(v.Sku, v.Name, v.CategoryId, v.Unit);
        await unitOfWork.SaveChangesAsync(ct);

        return ProductDto.From(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var product = await FindAsync(id, ct);

        if (await products.IsReferencedAsync(id, ct))
        {
            throw new ConflictException("PRODUCT_IN_USE", "Product has stock or receipt history.");
        }

        products.Remove(product);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Product> FindAsync(Guid id, CancellationToken ct)
        => await products.GetAsync(id, ct) ?? throw new NotFoundException("Product");

    private async Task<ProductRequest> ValidateAsync(ProductRequest request, Guid? excludeId, CancellationToken ct)
    {
        // SKU luôn viết hoa để "abc" và "ABC" không thành hai mã.
        var sku = Guard.Text(request.Sku, "SKU", 50).ToUpperInvariant();
        var name = Guard.Text(request.Name, "Name", 200);
        var unit = Guard.Text(request.Unit, "Unit", 50);

        if (await categories.GetAsync(request.CategoryId, ct) is null)
        {
            throw new ValidationException("Category does not exist.");
        }

        if (await products.SkuExistsAsync(sku, excludeId, ct))
        {
            throw new ConflictException("PRODUCT_SKU_EXISTS", "SKU already exists.");
        }

        return new ProductRequest(sku, name, request.CategoryId, unit);
    }
}
