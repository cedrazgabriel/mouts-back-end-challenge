using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Services;
using AutoMapper;
using FluentValidation;
using MediatR;
using System.Diagnostics;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

public class CancelSaleItemHandler : IRequestHandler<CancelSaleItemCommand, SaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public CancelSaleItemHandler(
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

    public async Task<SaleResult> Handle(CancelSaleItemCommand command, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleItemValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var currentUser = await _userRepository.GetByIdAsync(command.CurrentUserId, cancellationToken);
        UserAuthorizationService.EnsureCanManageSales(currentUser);

        var sale = await _saleRepository.GetByIdAsync(command.SaleId, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {command.SaleId} not found");

        sale.CancelItem(command.ItemId);
        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SalesList, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SaleById(command.SaleId), cancellationToken);
        Trace.TraceInformation("ItemCancelled: {0} - {1}", command.SaleId, command.ItemId);

        return _mapper.Map<SaleResult>(updatedSale);
    }
}
