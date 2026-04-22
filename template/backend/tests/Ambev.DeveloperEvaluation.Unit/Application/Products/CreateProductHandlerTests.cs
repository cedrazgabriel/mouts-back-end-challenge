using Ambev.DeveloperEvaluation.Application.Products;
using Ambev.DeveloperEvaluation.Application.Products.CreateProduct;
using Ambev.DeveloperEvaluation.Common.Caching;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentAssertions;
using FluentValidation;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Products;

public class CreateProductHandlerTests
{
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;
    private readonly IMapper _mapper;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _cacheService = Substitute.For<ICacheService>();
        _mapper = Substitute.For<IMapper>();
        _cacheService.RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);
        _handler = new CreateProductHandler(_productRepository, _userRepository, _cacheService, _mapper);
    }

    [Fact(DisplayName = "Given manager user When creating product Then persists product")]
    public async Task Handle_ManagerUser_PersistsProduct()
    {
        var command = GenerateValidCommand();
        var manager = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Active);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(manager);
        _productRepository.CreateAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            var product = call.Arg<Product>();
            product.Id = Guid.NewGuid();
            return product;
        });
        _mapper.Map<ProductResult>(Arg.Any<Product>()).Returns(call =>
        {
            var product = call.Arg<Product>();
            return new ProductResult { Id = product.Id, Description = product.Description, Price = product.Price };
        });

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Description.Should().Be(command.Description);
        result.Price.Should().Be(command.Price);
        await _productRepository.Received(1).CreateAsync(
            Arg.Is<Product>(product => product.Description == command.Description && product.Price == command.Price),
            Arg.Any<CancellationToken>());
        await _cacheService.Received(1).RemoveAsync(CacheKeys.ProductsList, Arg.Any<CancellationToken>());
    }

    [Fact(DisplayName = "Given customer user When creating product Then throws unauthorized access")]
    public async Task Handle_CustomerUser_ThrowsUnauthorizedAccess()
    {
        var command = GenerateValidCommand();
        var customer = GenerateUser(command.CurrentUserId, UserRole.Customer, UserStatus.Active);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(customer);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User role is not allowed for this operation");
    }

    [Fact(DisplayName = "Given inactive manager When creating product Then throws unauthorized access")]
    public async Task Handle_InactiveManager_ThrowsUnauthorizedAccess()
    {
        var command = GenerateValidCommand();
        var manager = GenerateUser(command.CurrentUserId, UserRole.Manager, UserStatus.Suspended);

        _userRepository.GetByIdAsync(command.CurrentUserId, Arg.Any<CancellationToken>()).Returns(manager);

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }

    [Fact(DisplayName = "Given invalid product data When creating product Then throws validation exception")]
    public async Task Handle_InvalidData_ThrowsValidationException()
    {
        var command = new CreateProductCommand();

        var act = () => _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static CreateProductCommand GenerateValidCommand()
    {
        return new CreateProductCommand
        {
            CurrentUserId = Guid.NewGuid(),
            Description = "Product Test",
            Price = 10
        };
    }

    private static User GenerateUser(Guid id, UserRole role, UserStatus status)
    {
        return new User
        {
            Id = id,
            Username = "User Test",
            Email = "user@test.com",
            Phone = "(11) 99999-9999",
            Password = "Test@123",
            Role = role,
            Status = status
        };
    }
}
