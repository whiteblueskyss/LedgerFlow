using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.VoucherNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.VoucherNumber).IsUnique();

        builder.Property(x => x.Date).IsRequired();

        builder.Property(x => x.VoucherType).IsRequired();

        builder.Property(x => x.IsPosted).IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasOne(x => x.FiscalYear)
            .WithMany(x => x.Transactions)
            .HasForeignKey(x => x.FiscalYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Lines)
            .WithOne(x => x.Transaction)
            .HasForeignKey(x => x.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}