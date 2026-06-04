namespace Payment.Payments.Dtos;
public record PaymentDto(
    Guid Id,
    Guid CustomerId,
    Guid? OrderId,
    string CardName,
    string CardNumber,
    string Expiration,
    string Cvv,
    int PaymentMethod,
    decimal Amount,
    string Currency,
    PaymentStatus Status,
    string? TransactionId);
