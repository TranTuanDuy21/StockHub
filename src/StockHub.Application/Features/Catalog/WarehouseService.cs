using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Catalog;

public sealed record WarehouseRequest(string Code, string Name, string Address);
public sealed record WarehouseDto(Guid Id, string Code, string Name, string Address)
{
    public static WarehouseDto From(Warehouse w) => new(w.Id, w.Code, w.Name, w.Address);
}

public sealed class WarehouseService(
    IWarehouseRepository warehouses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
{
    public async Task<PagedResult<WarehouseDto>> ListAsync(PageRequest page, CancellationToken ct = default)
        => (await warehouses.ListAsync(page.Normalize(), ct)).Map(WarehouseDto.From);

    public async Task<WarehouseDto> GetAsync(Guid id, CancellationToken ct = default)
        => WarehouseDto.From(await FindAsync(id, ct));

    public async Task<WarehouseDto> CreateAsync(WarehouseRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var v = await ValidateAsync(request, null, ct);

        var warehouse = new Warehouse(v.Code, v.Name, v.Address);
        warehouses.Add(warehouse);
        await unitOfWork.SaveChangesAsync(ct);

        return WarehouseDto.From(warehouse);
    }

    public async Task<WarehouseDto> UpdateAsync(Guid id, WarehouseRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var warehouse = await FindAsync(id, ct);
        var v = await ValidateAsync(request, id, ct);

        warehouse.Update(v.Code, v.Name, v.Address);
        await unitOfWork.SaveChangesAsync(ct);

        return WarehouseDto.From(warehouse);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.Admin);
        var warehouse = await FindAsync(id, ct);

        if (await warehouses.IsReferencedAsync(id, ct))
        {
            throw new ConflictException("WAREHOUSE_IN_USE", "Warehouse has stock or receipt history.");
        }

        warehouses.Remove(warehouse);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Warehouse> FindAsync(Guid id, CancellationToken ct)
        => await warehouses.GetAsync(id, ct) ?? throw new NotFoundException("Warehouse");

    private async Task<WarehouseRequest> ValidateAsync(WarehouseRequest request, Guid? excludeId, CancellationToken ct)
    {
        var code = Guard.Text(request.Code, "Code", 50).ToUpperInvariant();
        var name = Guard.Text(request.Name, "Name", 200);
        var address = Guard.Text(request.Address, "Address", 300);

        if (await warehouses.CodeExistsAsync(code, excludeId, ct))
        {
            throw new ConflictException("WAREHOUSE_CODE_EXISTS", "Warehouse code already exists.");
        }

        return new WarehouseRequest(code, name, address);
    }
}
