using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using ECommerce.Domain;
using FluentAssertions;
using Mapster;
using Moq;

namespace ECommerce.UnitTests;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IProductRepository> _products = new();

    private readonly CreateProductRequest command = new("From test", "TST-100", 100m, 5, 1);

    private CreateProductCommandHandler CreateSut()
    {
        _uow.Setup(u => u.Products).Returns(_products.Object);
        return new CreateProductCommandHandler(_uow.Object);
    }


    [Fact]
    public async Task Gecerli_Urun_Girildiginde_Handler_Geriye_ProductResponse_Doner()
    {
        var sut = CreateSut();
        var product = new Product { Name = "From test", Sku = "TST-100", Price = 100m, Stock = 5, CategoryId = 1 };
        //Act:
        var result = await sut.Handle(command, CancellationToken.None);

        //Assert:
        result.Should().BeOfType<ProductResponse>();
        _products.Verify(p => p.AddAsync(It.Is<Product>(x =>
            x.Name == command.Name &&
            x.Sku == command.Sku &&
            x.Price == command.Price &&
            x.Stock == command.Stock &&
            x.CategoryId == command.CategoryId)), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(), Times.Once);

    }
}
