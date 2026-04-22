using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesCommand, IReadOnlyCollection<SaleResult>>
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleRepository saleRepository, ICacheService cacheService, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<SaleResult>> Handle(ListSalesCommand command, CancellationToken cancellationToken)
    {
        return await _cacheService.GetOrCreateAsync(
            CacheKeys.SalesList,
            async token =>
            {
                var sales = await _saleRepository.ListAsync(token);
                return _mapper.Map<List<SaleResult>>(sales);
            },
            TimeSpan.FromMinutes(2),
            cancellationToken);
    }
}
