using Ambev.DeveloperEvaluation.Application.Sales;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class CancelSaleItemHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;
    private readonly CancelSaleItemHandler _handler;

    public CancelSaleItemHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _cacheService = Substitute.For<ICacheService>();
        _mapper = Substitute.For<IMapper>();
        _cacheService.RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        _handler = new CancelSaleItemHandler(_saleRepository, _userRepository, _cacheService, _mapper);
    }

    [Fact(DisplayName = "Given existing sale item When cancelling item Then updates sale")]
    public async Task Handle_ExistingSaleItem_UpdatesSale()
    {
        var item = SaleTestData.GenerateSaleItem(4, 100);
        item.Id = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale(item);
        sale.Id = Guid.NewGuid();
        var command = new CancelSaleItemCommand { SaleId = sale.Id, ItemId = item.Id, CurrentUserId = Guid.NewGuid() };
        var manager = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Active);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(manager);
        _saleRepository.GetByIdAsync(sale.Id, Arg.Any<CancellationToken>()).Returns(sale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>()).Returns(call => call.Arg<Sale>());
        _mapper.Map<SaleResult>(Arg.Any<Sale>()).Returns(call =>
        {
            var updatedSale = call.Arg<Sale>();
            return new SaleResult { Id = updatedSale.Id, TotalAmount = updatedSale.TotalAmount };
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.TotalAmount.Should().Be(0);
        item.IsCancelled.Should().BeTrue();
        await _saleRepository.Received(1).UpdateAsync(
            Arg.Is<Sale>(updatedSale => updatedSale.Items.Single().IsCancelled),
            Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(CacheKeys.SalesList, Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(CacheKeys.SaleById(sale.Id), Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given empty identifiers When cancelling item Then throws validation exception")]
    public async Task Handle_EmptyIdentifiers_ThrowsValidationException()
    {
        var command = new CancelSaleItemCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact(DisplayName = "Given missing sale When cancelling item Then throws key not found")]
    public async Task Handle_MissingSale_ThrowsKeyNotFound()
    {
        var command = new CancelSaleItemCommand { SaleId = Guid.NewGuid(), ItemId = Guid.NewGuid(), CurrentUserId = Guid.NewGuid() };
        var manager = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Active);
        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(manager);
        _saleRepository.GetByIdAsync(command.SaleId, Arg.Any<CancellationToken>()).Returns((Sale?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    private static User GenerateUser(Guid id, UserRole role, UserStatus status)
    {
        return new User
        {
            Id = id,
            Username = "Manager Test",
            Email = "manager@test.com",
            Phone = "(11) 99999-9999",
            Password = "Test@123",
            Role = role,
            Status = status
        };
    }
}
