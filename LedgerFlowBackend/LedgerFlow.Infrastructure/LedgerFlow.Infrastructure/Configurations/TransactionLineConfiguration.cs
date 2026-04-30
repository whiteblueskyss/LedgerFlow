using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TransactionLineConfiguration : IEntityTypeConfiguration<TransactionLine>
{
    public void Configure(EntityTypeBuilder<TransactionLine> builder)
    {
        builder.ToTable("TransactionLines");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DebitAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.CreditAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.HasOne(x => x.LedgerAccount)
            .WithMany(x => x.TransactionLines)
            .HasForeignKey(x => x.LedgerAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}