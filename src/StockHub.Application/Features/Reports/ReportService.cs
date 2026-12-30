using System.Globalization;
using System.Text;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Reports;

public sealed record StockRow(
    string WarehouseCode, string Sku, string ProductName, string Unit, decimal Quantity);

public sealed record MovementRow(
    DateTimeOffset ApprovedAtUtc, string ReceiptCode, ReceiptType Type,
    string WarehouseCode, string Sku, decimal Quantity, decimal UnitPrice);

public sealed record StockFilter(Guid? WarehouseId = null, Guid? ProductId = null);

/// <summary>Khoảng thời gian nửa mở: FromUtc &lt;= ApprovedAt &lt; ToUtc.</summary>
public sealed record MovementFilter(
    DateTimeOffset FromUtc, DateTimeOffset ToUtc, Guid? WarehouseId = null, Guid? ProductId = null);

public interface IReportQueries
{
    /// <summary>Sắp xếp theo mã kho rồi SKU.</summary>
    Task<IReadOnlyList<StockRow>> GetStockAsync(StockFilter filter, CancellationToken ct);

    /// <summary>Chỉ phiếu Approved, sắp xếp theo thời điểm duyệt, mã phiếu, SKU.</summary>
    Task<IReadOnlyList<MovementRow>> GetMovementsAsync(MovementFilter filter, CancellationToken ct);
}

public sealed class ReportService(IReportQueries queries, ICurrentUser currentUser)
{
    public const int MaxRangeDays = 366;

    public Task<IReadOnlyList<StockRow>> GetStockAsync(StockFilter filter, CancellationToken ct = default)
    {
        // Ai đăng nhập cũng xem được tồn.
        return queries.GetStockAsync(filter, ct);
    }

    public Task<IReadOnlyList<MovementRow>> GetMovementsAsync(MovementFilter filter, CancellationToken ct = default)
    {
        // Giả định: lịch sử (có đơn giá) chỉ Admin và Accountant xem.
        Guard.Role(currentUser, UserRole.Admin, UserRole.Accountant);

        if (filter.ToUtc <= filter.FromUtc)
        {
            throw new ValidationException("ToUtc must be after FromUtc.");
        }

        if ((filter.ToUtc - filter.FromUtc).TotalDays > MaxRangeDays)
        {
            throw new ValidationException($"Date range cannot exceed {MaxRangeDays} days.");
        }

        return queries.GetMovementsAsync(filter, ct);
    }

    public async Task<byte[]> ExportStockCsvAsync(StockFilter filter, CancellationToken ct = default)
    {
        var rows = await GetStockAsync(filter, ct);

        return CsvWriter.Write(
            ["Warehouse", "SKU", "Product", "Unit", "Quantity"],
            rows.Select(r => new[]
            {
                CsvWriter.Text(r.WarehouseCode), CsvWriter.Text(r.Sku), CsvWriter.Text(r.ProductName),
                CsvWriter.Text(r.Unit), r.Quantity.ToString(CultureInfo.InvariantCulture)
            }));
    }
}

public static class CsvWriter
{
    /// <summary>Chặn CSV/formula injection khi mở bằng Excel.</summary>
    public static string Text(string value)
        => value.Length > 0 && "=+-@\t\r".Contains(value[0]) ? "'" + value : value;

    public static byte[] Write(IReadOnlyList<string> header, IEnumerable<IReadOnlyList<string>> rows)
    {
        var csv = new StringBuilder();

        foreach (var row in rows.Prepend(header))
        {
            csv.AppendJoin(',', row.Select(Escape)).Append("\r\n");
        }

        // BOM để Excel đọc đúng tiếng Việt.
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
    }

    private static string Escape(string field)
        => field.IndexOfAny([',', '"', '\r', '\n']) >= 0
            ? "\"" + field.Replace("\"", "\"\"") + "\""
            : field;
}
