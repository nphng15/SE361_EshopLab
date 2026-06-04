namespace Payment.Payments.Features.CreatePayment;

public record CreatePaymentRequest(PaymentDto Payment);
public record CreatePaymentResponse(Guid Id);

public class CreatePaymentEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/payments", async (CreatePaymentRequest request, ISender sender) =>
        {
            var command = request.Adapt<CreatePaymentCommand>();
            var result = await sender.Send(command);
            var response = result.Adapt<CreatePaymentResponse>();

            return Results.Created($"/payments/{response.Id}", response);
        })
        .WithName("CreatePayment")
        .Produces<CreatePaymentResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Create Payment")
        .WithDescription("Create Payment");
    }
}
