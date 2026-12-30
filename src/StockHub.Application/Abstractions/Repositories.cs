using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Abstractions;

public interface ICategoryRepository
{
    Task<Category?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<Category>> ListAsync(PageRequest page, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct);
    Task<bool> HasProductsAsync(Guid id, CancellationToken ct);
    void Add(Category category);
    void Remove(Category category);
}

public interface IProductRepository
{
    Task<Product?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<Product>> ListAsync(PageRequest page, CancellationToken ct);
    Task<bool> SkuExistsAsync(string sku, Guid? excludeId, CancellationToken ct);
    /// <summary>Đã có tồn kho hoặc dòng phiếu tham chiếu.</summary>
    Task<bool> IsReferencedAsync(Guid id, CancellationToken ct);
    void Add(Product product);
    void Remove(Product product);
}

public interface IWarehouseRepository
{
    Task<Warehouse?> GetAsync(Guid id, CancellationToken ct);
    Task<PagedResult<Warehouse>> ListAsync(PageRequest page, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct);
    Task<bool> IsReferencedAsync(Guid id, CancellationToken ct);
    void Add(Warehouse warehouse);
    void Remove(Warehouse warehouse);
}

public interface IReceiptRepository
{
    /// <summary>Phải Include Items.</summary>
    Task<Receipt?> GetAsync(Guid id, CancellationToken ct);

    /// <summary>Include Items và khóa dòng phiếu (SELECT ... FOR UPDATE) trong transaction.</summary>
    Task<Receipt?> GetForUpdateAsync(Guid id, CancellationToken ct);

    Task<PagedResult<Receipt>> ListAsync(ReceiptStatus? status, PageRequest page, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    void Add(Receipt receipt);
}

public interface IInventoryRepository
{
    /// <summary>
    /// Khóa dòng tồn của cặp kho - sản phẩm; chưa có thì tạo với số lượng 0.
    /// Cài đặt cần INSERT ... ON CONFLICT DO NOTHING rồi SELECT ... FOR UPDATE.
    /// </summary>
    Task<Inventory> GetOrCreateForUpdateAsync(Guid warehouseId, Guid productId, CancellationToken ct);
}

public interface IApprovalTokenRepository
{
    /// <summary>Tìm theo hash và khóa dòng token trong transaction.</summary>
    Task<ApprovalToken?> GetByHashForUpdateAsync(string tokenHash, CancellationToken ct);

    /// <summary>Thu hồi mọi token chưa dùng của phiếu.</summary>
    Task DeleteUnusedAsync(Guid receiptId, CancellationToken ct);

    void Add(ApprovalToken token);
}
