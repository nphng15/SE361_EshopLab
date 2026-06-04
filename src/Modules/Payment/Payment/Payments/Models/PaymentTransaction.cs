namespace Payment.Payments.Models;
public class PaymentTransaction : Aggregate<Guid>
{
    public Guid CustomerId { get; private set; }
    public Guid? OrderId { get; private set; }
    public string CardName { get; private set; } = default!;
    public string CardNumber { get; private set; } = default!;
    public string Expiration { get; private set; } = default!;
    public string Cvv { get; private set; } = default!;
    public int PaymentMethod { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string? TransactionId { get; private set; }

    public static PaymentTransaction Create(
        Guid id,
        Guid customerId,
        Guid? orderId,
        string cardName,
        string cardNumber,
        string expiration,
        string cvv,
        int paymentMethod,
        decimal amount,
        string currency)
    {
        ArgumentException.ThrowIfNullOrEmpty(cardName);
        ArgumentException.ThrowIfNullOrEmpty(cardNumber);
        ArgumentException.ThrowIfNullOrEmpty(expiration);
        ArgumentException.ThrowIfNullOrEmpty(cvv);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(paymentMethod);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        return new PaymentTransaction
        {
            Id = id,
            CustomerId = customerId,
            OrderId = orderId,
            CardName = cardName,
            CardNumber = cardNumber,
            Expiration = expiration,
            Cvv = cvv,
            PaymentMethod = paymentMethod,
            Amount = amount,
            Currency = string.IsNullOrWhiteSpace(currency) ? "VND" : currency.ToUpperInvariant(),
            Status = PaymentStatus.Pending
        };
    }

    public void UpdateStatus(PaymentStatus status, string? transactionId)
    {
        Status = status;
        TransactionId = transactionId;
    }
}
