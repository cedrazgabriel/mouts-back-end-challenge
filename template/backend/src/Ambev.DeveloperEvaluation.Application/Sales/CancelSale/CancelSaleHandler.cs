using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Services;
using AutoMapper;
using FluentValidation;
using MediatR;
using System.Diagnostics;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSale;

public class CancelSaleHandler : IRequestHandler<CancelSaleCommand, SaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public CancelSaleHandler(
        ISaleRepository saleRepository,
        IUserRepository userRepository,
        ICacheService cacheService,
        IMapper mapper)
    {
        _saleRepository = saleRepository;
        _userRepository = userRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<SaleResult> Handle(CancelSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var currentUser = await _userRepository.GetByIdAsync(command.CurrentUserId, cancellationToken);
        UserAuthorizationService.EnsureCanManageSales(currentUser);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} not found");

        sale.Cancel();
        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SalesList, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SaleById(command.Id), cancellationToken);
        Trace.TraceInformation("SaleCancelled: {0} - {1}", updatedSale.Id, updatedSale.SaleNumber);

        return _mapper.Map<SaleResult>(updatedSale);
    }
}
