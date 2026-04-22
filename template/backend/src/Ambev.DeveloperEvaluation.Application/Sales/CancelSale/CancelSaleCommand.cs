using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

public class CancelSaleCommand : IRequest<SaleResult>
{
    public Guid Id { get; set; }
    public Guid CurrentUserId { get; set; }
}
