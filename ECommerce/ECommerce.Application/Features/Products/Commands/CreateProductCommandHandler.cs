using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using ECommerce.Domain;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class CreateProductCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateProductRequest, ProductResponse>
{
    public async Task<ProductResponse> Handle(CreateProductRequest request)
    {
        var product = request.Adapt<Product>();
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsync();

        return product.Adapt<ProductResponse>();
    }

    public async Task<ProductResponse> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = request.Adapt<Product>();
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsync();

        return product.Adapt<ProductResponse>();
    }
}
