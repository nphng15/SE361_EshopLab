namespace Payment.Payments.Features.GetPaymentById;

public record GetPaymentByIdResponse(PaymentDto Payment);

public class GetPaymentByIdEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments/{id}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetPaymentByIdQuery(id));
            var response = result.Adapt<GetPaymentByIdResponse>();

            return Results.Ok(response);
        })
        .WithName("GetPaymentById")
        .Produces<GetPaymentByIdResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Get Payment By Id")
        .WithDescription("Get Payment By Id");
    }
}
