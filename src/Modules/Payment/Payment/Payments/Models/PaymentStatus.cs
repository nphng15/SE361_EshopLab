namespace Payment.Payments.Models;
public enum PaymentStatus
{
    Pending = 1,
    Authorized = 2,
    Completed = 3,
    Failed = 4,
    Refunded = 5,
    Canceled = 6
}
