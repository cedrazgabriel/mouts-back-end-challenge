using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Products.GetProduct;

public class GetProductHandler : IRequestHandler<GetProductCommand, ProductResult>
{
    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public GetProductHandler(IProductRepository productRepository, ICacheService cacheService, IMapper mapper)
    {
        _productRepository = productRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<ProductResult> Handle(GetProductCommand command, CancellationToken cancellationToken)
    {
        var validator = new GetProductValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        return await _cacheService.GetOrCreateAsync(
            CacheKeys.ProductById(command.Id),
            async token =>
            {
                var product = await _productRepository.GetByIdAsync(command.Id, token);
                if (product is null)
                    throw new KeyNotFoundException($"Product with ID {command.Id} not found");

                return _mapper.Map<ProductResult>(product);
            },
            TimeSpan.FromMinutes(10),
            cancellationToken);
    }
}
