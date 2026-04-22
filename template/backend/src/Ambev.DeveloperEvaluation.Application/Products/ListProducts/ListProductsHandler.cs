using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.ListProducts;

public class ListProductsHandler : IRequestHandler<ListProductsCommand, IReadOnlyCollection<ProductResult>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public ListProductsHandler(IProductRepository productRepository, ICacheService cacheService, IMapper mapper)
    {
        _productRepository = productRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<ProductResult>> Handle(ListProductsCommand command, CancellationToken cancellationToken)
    {
        return await _cacheService.GetOrCreateAsync(
            CacheKeys.ProductsList,
            async token =>
            {
                var products = await _productRepository.ListAsync(token);
                return _mapper.Map<List<ProductResult>>(products);
            },
            TimeSpan.FromMinutes(10),
            cancellationToken);
    }
}
