using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.GetSale;

public class GetSaleHandler : IRequestHandler<GetSaleCommand, SaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public GetSaleHandler(ISaleRepository saleRepository, ICacheService cacheService, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<SaleResult> Handle(GetSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new GetSaleValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        return await _cacheService.GetOrCreateAsync(
            CacheKeys.SaleById(command.Id),
            async token =>
            {
                var sale = await _saleRepository.GetByIdAsync(command.Id, token);
                if (sale is null)
                    throw new KeyNotFoundException($"Sale with ID {command.Id} not found");

                return _mapper.Map<SaleResult>(sale);
            },
            TimeSpan.FromMinutes(2),
            cancellationToken);
    }
}
