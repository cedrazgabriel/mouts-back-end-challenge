using Ambev.DeveloperEvaluation.Application.Sales;
using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Sales;

public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;
    private readonly CreateSaleHandler _handler;

    public CreateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _productRepository = Substitute.For<IProductRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _cacheService = Substitute.For<ICacheService>();
        _mapper = Substitute.For<IMapper>();
        _cacheService.RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        _handler = new CreateSaleHandler(_saleRepository, _productRepository, _userRepository, _cacheService, _mapper);
    }

    [Fact(DisplayName = "Given valid sale data When creating sale Then persists sale with calculated totals")]
    public async Task Handle_ValidRequest_PersistsSaleWithCalculatedTotals()
    {
        var command = GenerateValidCommand(quantity: 10, unitPrice: 100);
        var saleId = Guid.NewGuid();
        var manager = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Active);
        var product = new Product("Product Test", 100) { Id = command.Items.Single().ProductId };

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(manager);
        _productRepository.GetByIdAsync(product.Id, Arg.Any<CancellationToken>()).Returns(product);
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var sale = call.Arg<Sale>();
                sale.Id = saleId;
                return sale;
            });

        _mapper.Map<SaleResult>(Arg.Any<Sale>())
            .Returns(call =>
            {
                var sale = call.Arg<Sale>();
                return new SaleResult { Id = sale.Id, TotalAmount = sale.TotalAmount };
            });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Id.Should().Be(saleId);
        result.TotalAmount.Should().Be(800);
        await _saleRepository.Received(1).CreateAsync(
            Arg.Is<Sale>(sale =>
                sale.TotalAmount == 800 &&
                sale.Items.Single().DiscountPercentage == 0.20m &&
                sale.Items.Single().DiscountAmount == 200),
            Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(CacheKeys.SalesList, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given invalid sale data When creating sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var command = new CreateSaleCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact(DisplayName = "Given inactive user When creating sale Then throws unauthorized access")]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedAccess()
    {
        var command = GenerateValidCommand(quantity: 4, unitPrice: 100);
        var user = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Inactive);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(user);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }

    [Fact(DisplayName = "Given customer role When creating sale Then throws unauthorized access")]
    public async Task Handle_CustomerRole_ThrowsUnauthorizedAccess()
    {
        var command = GenerateValidCommand(quantity: 4, unitPrice: 100);
        var user = GenerateUser(command.CurrentUserId, UserRole.Customer, UserStatus.Active);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(user);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User role is not allowed for this operation");
    }

    [Fact(DisplayName = "Given item quantity above 20 When creating sale Then throws validation exception")]
    public async Task Handle_QuantityAboveTwenty_ThrowsValidationException()
    {
        var command = GenerateValidCommand(quantity: 21, unitPrice: 100);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static CreateSaleCommand GenerateValidCommand(int quantity, decimal unitPrice)
    {
        return new CreateSaleCommand
        {
            SaleNumber = "SALE-001",
            SaleDate = DateTime.UtcNow,
            CurrentUserId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer Test",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch Test",
            Items =
            [
                new SaleItemCommand
                {
                    ProductId = Guid.NewGuid(),
                    Quantity = quantity
                }
            ]
        };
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
