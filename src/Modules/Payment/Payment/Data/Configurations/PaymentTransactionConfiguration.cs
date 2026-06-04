namespace Payment.Data.Configurations;
public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.CustomerId).IsRequired();

        builder.Property(p => p.OrderId);

        builder.Property(p => p.CardName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.CardNumber)
            .HasMaxLength(24)
            .IsRequired();

        builder.Property(p => p.Expiration)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(p => p.Cvv)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(p => p.PaymentMethod).IsRequired();

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.TransactionId)
            .HasMaxLength(100);
    }
}
