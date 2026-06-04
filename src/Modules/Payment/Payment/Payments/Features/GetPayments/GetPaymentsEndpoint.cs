namespace Payment.Payments.Features.GetPayments;

public record GetPaymentsResponse(PaginatedResult<PaymentDto> Payments);

public class GetPaymentsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/payments", async ([AsParameters] PaginationRequest request, ISender sender) =>
        {
            var result = await sender.Send(new GetPaymentsQuery(request));
            var response = result.Adapt<GetPaymentsResponse>();

            return Results.Ok(response);
        })
        .WithName("GetPayments")
        .Produces<GetPaymentsResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get Payments")
        .WithDescription("Get Payments");
    }
}
