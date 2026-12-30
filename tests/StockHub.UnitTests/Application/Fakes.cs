using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.UnitTests.Application;

internal sealed class FakeUser : ICurrentUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public UserRole Role { get; set; }
}

/// <summary>Chạy action trực tiếp. KHÔNG mô phỏng rollback hay khóa: phần đó cần PostgreSQL thật.</summary>
internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        SaveCount++;
        return Task.CompletedTask;
    }

    public Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct)
        => action(ct);
}

internal sealed class FakeReceipts : IReceiptRepository
{
    public List<Receipt> Items { get; } = [];

    private Task<Receipt?> Find(Guid id) => Task.FromResult(Items.FirstOrDefault(r => r.Id == id));

    public Task<Receipt?> GetAsync(Guid id, CancellationToken ct) => Find(id);
    public Task<Receipt?> GetForUpdateAsync(Guid id, CancellationToken ct) => Find(id);
    public Task<PagedResult<Receipt>> ListAsync(ReceiptStatus? status, PageRequest page, CancellationToken ct)
        => Task.FromResult(new PagedResult<Receipt>(Items, page.Page, page.PageSize, Items.Count));
    public Task<bool> CodeExistsAsync(string code, CancellationToken ct)
        => Task.FromResult(Items.Any(r => r.Code == code));
    public void Add(Receipt receipt) => Items.Add(receipt);
}

internal sealed class FakeTokens : IApprovalTokenRepository
{
    public List<ApprovalToken> Items { get; } = [];

    public Task<ApprovalToken?> GetByHashForUpdateAsync(string tokenHash, CancellationToken ct)
        => Task.FromResult(Items.FirstOrDefault(t => t.TokenHash == tokenHash));

    public Task DeleteUnusedAsync(Guid receiptId, CancellationToken ct)
    {
        Items.RemoveAll(t => t.ReceiptId == receiptId && !t.IsUsed);
        return Task.CompletedTask;
    }

    public void Add(ApprovalToken token) => Items.Add(token);
}

internal sealed class FakeInventories : IInventoryRepository
{
    private readonly Dictionary<(Guid, Guid), Inventory> _items = [];

    public Inventory Get(Guid warehouseId, Guid productId)
    {
        if (!_items.TryGetValue((warehouseId, productId), out var stock))
        {
            _items[(warehouseId, productId)] = stock = new Inventory(warehouseId, productId);
        }

        return stock;
    }

    public Task<Inventory> GetOrCreateForUpdateAsync(Guid warehouseId, Guid productId, CancellationToken ct)
        => Task.FromResult(Get(warehouseId, productId));
}

internal sealed class FakeUsers : IUserDirectory
{
    public bool Active { get; set; } = true;

    public Task<bool> IsActiveAsync(Guid userId, CancellationToken ct) => Task.FromResult(Active);

    public Task<string?> GetActiveAccountantEmailAsync(Guid userId, CancellationToken ct)
        => Task.FromResult<string?>(Active ? "ketoan@example.test" : null);
}

internal sealed class FakeNotifier : IApprovalNotifier
{
    public List<ApprovalRequest> Sent { get; } = [];

    public Task SendApprovalRequestAsync(ApprovalRequest request, CancellationToken ct)
    {
        Sent.Add(request);
        return Task.CompletedTask;
    }
}

internal sealed class UnusedWarehouses : IWarehouseRepository
{
    public Task<Warehouse?> GetAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    public Task<PagedResult<Warehouse>> ListAsync(PageRequest page, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> IsReferencedAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    public void Add(Warehouse warehouse) => throw new NotSupportedException();
    public void Remove(Warehouse warehouse) => throw new NotSupportedException();
}

internal sealed class UnusedProducts : IProductRepository
{
    public Task<Product?> GetAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    public Task<PagedResult<Product>> ListAsync(PageRequest page, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> SkuExistsAsync(string sku, Guid? excludeId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> IsReferencedAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    public void Add(Product product) => throw new NotSupportedException();
    public void Remove(Product product) => throw new NotSupportedException();
}
