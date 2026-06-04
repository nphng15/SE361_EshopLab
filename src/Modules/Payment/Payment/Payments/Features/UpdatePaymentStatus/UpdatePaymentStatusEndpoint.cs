namespace Payment.Payments.Features.UpdatePaymentStatus;

public record UpdatePaymentStatusRequest(PaymentStatus Status, string? TransactionId);
public record UpdatePaymentStatusResponse(bool IsSuccess);

public class UpdatePaymentStatusEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/payments/{id}/status", async (Guid id, UpdatePaymentStatusRequest request, ISender sender) =>
        {
            var command = new UpdatePaymentStatusCommand(id, request.Status, request.TransactionId);
            var result = await sender.Send(command);
            var response = result.Adapt<UpdatePaymentStatusResponse>();

            return Results.Ok(response);
        })
        .WithName("UpdatePaymentStatus")
        .Produces<UpdatePaymentStatusResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Update Payment Status")
        .WithDescription("Update Payment Status");
    }
}
