using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Catalog;

public sealed record CategoryRequest(string Name);
public sealed record CategoryDto(Guid Id, string Name)
{
    public static CategoryDto From(Category c) => new(c.Id, c.Name);
}

public sealed class CategoryService(
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
{
    public async Task<PagedResult<CategoryDto>> ListAsync(PageRequest page, CancellationToken ct = default)
        => (await categories.ListAsync(page.Normalize(), ct)).Map(CategoryDto.From);

    public async Task<CategoryDto> GetAsync(Guid id, CancellationToken ct = default)
        => CategoryDto.From(await FindAsync(id, ct));

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var name = await ValidateAsync(request, null, ct);

        var category = new Category(name);
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(ct);

        return CategoryDto.From(category);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, CategoryRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var category = await FindAsync(id, ct);

        category.Rename(await ValidateAsync(request, id, ct));
        await unitOfWork.SaveChangesAsync(ct);

        return CategoryDto.From(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var category = await FindAsync(id, ct);

        if (await categories.HasProductsAsync(id, ct))
        {
            throw new ConflictException("CATEGORY_IN_USE", "Category still has products.");
        }

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Category> FindAsync(Guid id, CancellationToken ct)
        => await categories.GetAsync(id, ct) ?? throw new NotFoundException("Category");

    private async Task<string> ValidateAsync(CategoryRequest request, Guid? excludeId, CancellationToken ct)
    {
        var name = Guard.Text(request.Name, "Name", 100);

        if (await categories.NameExistsAsync(name, excludeId, ct))
        {
            throw new ConflictException("CATEGORY_NAME_EXISTS", "Category name already exists.");
        }

        return name;
    }
}
