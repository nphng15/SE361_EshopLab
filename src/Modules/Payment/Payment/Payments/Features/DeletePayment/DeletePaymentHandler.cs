namespace Payment.Payments.Features.DeletePayment;

public record DeletePaymentCommand(Guid PaymentId)
    : ICommand<DeletePaymentResult>;
public record DeletePaymentResult(bool IsSuccess);

public class DeletePaymentCommandValidator : AbstractValidator<DeletePaymentCommand>
{
    public DeletePaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty().WithMessage("PaymentId is required");
    }
}

internal class DeletePaymentHandler(PaymentDbContext dbContext)
    : ICommandHandler<DeletePaymentCommand, DeletePaymentResult>
{
    public async Task<DeletePaymentResult> Handle(DeletePaymentCommand command, CancellationToken cancellationToken)
    {
        var payment = await dbContext.PaymentTransactions.FindAsync([command.PaymentId], cancellationToken);

        if (payment is null)
        {
            throw new PaymentNotFoundException(command.PaymentId);
        }

        dbContext.PaymentTransactions.Remove(payment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new DeletePaymentResult(true);
    }
}
