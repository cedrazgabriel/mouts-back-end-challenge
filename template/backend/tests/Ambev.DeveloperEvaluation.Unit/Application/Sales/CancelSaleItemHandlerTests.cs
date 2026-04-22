using Ambev.DeveloperEvaluation.Application.Sales;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
using Ambev.DeveloperEvaluation.Domain.Entities;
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
    private readonly IMapper _mapper;
    private readonly CancelSaleItemHandler _handler;

    public CancelSaleItemHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new CancelSaleItemHandler(_saleRepository, _mapper);
    }

    [Fact(DisplayName = "Given existing sale item When cancelling item Then updates sale")]
    public async Task Handle_ExistingSaleItem_UpdatesSale()
    {
        var item = SaleTestData.GenerateSaleItem(4, 100);
        item.Id = Guid.NewGuid();
        var sale = SaleTestData.GenerateValidSale(item);
        sale.Id = Guid.NewGuid();
        var command = new CancelSaleItemCommand { SaleId = sale.Id, ItemId = item.Id };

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
        var command = new CancelSaleItemCommand { SaleId = Guid.NewGuid(), ItemId = Guid.NewGuid() };
        _saleRepository.GetByIdAsync(command.SaleId, Arg.Any<CancellationToken>()).Returns((Sale?)null);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}
