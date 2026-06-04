namespace Payment.Payments.Features.CreatePayment;

public record CreatePaymentCommand(PaymentDto Payment)
    : ICommand<CreatePaymentResult>;
public record CreatePaymentResult(Guid Id);

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.Payment.CustomerId).NotEmpty().WithMessage("CustomerId is required");
        RuleFor(x => x.Payment.CardName).NotEmpty().WithMessage("CardName is required");
        RuleFor(x => x.Payment.CardNumber).NotEmpty().WithMessage("CardNumber is required");
        RuleFor(x => x.Payment.Expiration).NotEmpty().WithMessage("Expiration is required");
        RuleFor(x => x.Payment.Cvv).NotEmpty().Length(3).WithMessage("Cvv must contain 3 characters");
        RuleFor(x => x.Payment.PaymentMethod).GreaterThan(0).WithMessage("PaymentMethod must be greater than 0");
        RuleFor(x => x.Payment.Amount).GreaterThan(0).WithMessage("Amount must be greater than 0");
        RuleFor(x => x.Payment.Currency).NotEmpty().MaximumLength(3).WithMessage("Currency is required");
    }
}

internal class CreatePaymentHandler(PaymentDbContext dbContext)
    : ICommandHandler<CreatePaymentCommand, CreatePaymentResult>
{
    public async Task<CreatePaymentResult> Handle(CreatePaymentCommand command, CancellationToken cancellationToken)
    {
        var payment = PaymentTransaction.Create(
            Guid.NewGuid(),
            command.Payment.CustomerId,
            command.Payment.OrderId,
            command.Payment.CardName,
            command.Payment.CardNumber,
            command.Payment.Expiration,
            command.Payment.Cvv,
            command.Payment.PaymentMethod,
            command.Payment.Amount,
            command.Payment.Currency);

        dbContext.PaymentTransactions.Add(payment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResult(payment.Id);
    }
}
