using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Services;
using AutoMapper;
using FluentValidation;
using MediatR;
using System.Diagnostics;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, SaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;

    public UpdateSaleHandler(
        ISaleRepository saleRepository,
        IProductRepository productRepository,
        IUserRepository userRepository,
        ICacheService cacheService,
        IMapper mapper)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        _cacheService = cacheService;
        _mapper = mapper;
    }

    public async Task<SaleResult> Handle(UpdateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var currentUser = await _userRepository.GetByIdAsync(command.CurrentUserId, cancellationToken);
        UserAuthorizationService.EnsureCanManageSales(currentUser);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} not found");

        var items = new List<SaleItem>();
        foreach (var item in command.Items)
        {
            var product = await _productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
                throw new KeyNotFoundException($"Product with ID {item.ProductId} not found");

            items.Add(new SaleItem(
                product.Id,
                product.Description,
                item.Quantity,
                product.Price));
        }

        sale.Update(
            command.SaleNumber,
            command.SaleDate,
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName,
            items);

        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SalesList, cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.SaleById(command.Id), cancellationToken);
        Trace.TraceInformation("SaleModified: {0} - {1}", updatedSale.Id, updatedSale.SaleNumber);

        return _mapper.Map<SaleResult>(updatedSale);
    }
}
