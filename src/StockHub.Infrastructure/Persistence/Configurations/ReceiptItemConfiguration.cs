
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Configurations;

public class ReceiptItemConfiguration
    : IEntityTypeConfiguration<ReceiptItem>
{
    public void Configure(
        EntityTypeBuilder<ReceiptItem> builder)
    {
        builder.ToTable("StockReceiptItems", table =>
        {
            table.HasCheckConstraint(
                "CK_StockReceiptItems_Quantity_Positive",
                "\"Quantity\" > 0");

            table.HasCheckConstraint(
                "CK_StockReceiptItems_UnitPrice_NonNegative",
                "\"UnitPrice\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ReceiptId)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .IsRequired()
            .HasPrecision(18, 3);

        builder.Property(x => x.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired(false);

        builder.HasIndex(x => new
        {
            x.ReceiptId,
            x.ProductId
        })
            .IsUnique();

        builder.HasIndex(x => x.ProductId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
