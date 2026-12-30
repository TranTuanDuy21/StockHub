
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Configurations;

public class ApprovalTokenConfiguration
    : IEntityTypeConfiguration<ApprovalToken>
{
    public void Configure(
        EntityTypeBuilder<ApprovalToken> builder)
    {
        builder.ToTable("ApprovalTokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.ReceiptId)
            .IsRequired();

        builder.Property(x => x.AccountantId)
            .IsRequired();

        builder.Property(x => x.TokenHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.ExpiresAtUtc)
            .IsRequired();

        builder.Property(x => x.UsedAtUtc)
            .IsRequired(false);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired(false);

        builder.Ignore(x => x.IsUsed);

        builder.HasIndex(x => x.TokenHash)
            .IsUnique();

        builder.HasIndex(x => new
        {
            x.ReceiptId,
            x.AccountantId
        });

        builder.HasIndex(x => x.ExpiresAtUtc);

        builder.HasOne<Receipt>()
            .WithMany()
            .HasForeignKey(x => x.ReceiptId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.AccountantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
