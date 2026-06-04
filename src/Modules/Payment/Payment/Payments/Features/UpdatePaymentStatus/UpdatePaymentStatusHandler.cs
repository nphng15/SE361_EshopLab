namespace Payment.Payments.Features.UpdatePaymentStatus;

public record UpdatePaymentStatusCommand(Guid Id, PaymentStatus Status, string? TransactionId)
    : ICommand<UpdatePaymentStatusResult>;
public record UpdatePaymentStatusResult(bool IsSuccess);

public class UpdatePaymentStatusCommandValidator : AbstractValidator<UpdatePaymentStatusCommand>
{
    public UpdatePaymentStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("PaymentId is required");
        RuleFor(x => x.Status).IsInEnum().WithMessage("Status is invalid");
    }
}

internal class UpdatePaymentStatusHandler(PaymentDbContext dbContext)
    : ICommandHandler<UpdatePaymentStatusCommand, UpdatePaymentStatusResult>
{
    public async Task<UpdatePaymentStatusResult> Handle(UpdatePaymentStatusCommand command, CancellationToken cancellationToken)
    {
        var payment = await dbContext.PaymentTransactions.FindAsync([command.Id], cancellationToken);

        if (payment is null)
        {
            throw new PaymentNotFoundException(command.Id);
        }

        payment.UpdateStatus(command.Status, command.TransactionId);
        dbContext.PaymentTransactions.Update(payment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdatePaymentStatusResult(true);
    }
}
