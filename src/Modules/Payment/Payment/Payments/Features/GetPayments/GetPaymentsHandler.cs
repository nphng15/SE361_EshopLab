namespace Payment.Payments.Features.GetPayments;

public record GetPaymentsQuery(PaginationRequest PaginationRequest)
    : IQuery<GetPaymentsResult>;
public record GetPaymentsResult(PaginatedResult<PaymentDto> Payments);

internal class GetPaymentsHandler(PaymentDbContext dbContext)
    : IQueryHandler<GetPaymentsQuery, GetPaymentsResult>
{
    public async Task<GetPaymentsResult> Handle(GetPaymentsQuery query, CancellationToken cancellationToken)
    {
        var pageIndex = query.PaginationRequest.PageIndex;
        var pageSize = query.PaginationRequest.PageSize;

        var totalCount = await dbContext.PaymentTransactions.LongCountAsync(cancellationToken);

        var payments = await dbContext.PaymentTransactions
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Skip(pageSize * pageIndex)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new GetPaymentsResult(
            new PaginatedResult<PaymentDto>(
                pageIndex,
                pageSize,
                totalCount,
                payments.Adapt<List<PaymentDto>>()));
    }
}
