using Shared.Exceptions;

namespace Payment.Payments.Exceptions;
public class PaymentNotFoundException(Guid paymentId)
    : NotFoundException("Payment", paymentId)
{
}
