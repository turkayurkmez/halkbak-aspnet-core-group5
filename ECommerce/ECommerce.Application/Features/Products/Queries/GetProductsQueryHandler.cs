using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public class GetProductsQueryHandler(IUnitOfWork uow) : IRequestHandler<GetProductsRequest, IReadOnlyList<ProductResponse>>
{
    public async Task<IReadOnlyList<ProductResponse>> Handle(GetProductsRequest request, CancellationToken cancellationToken)
    {
        var products = await uow.Products.ListAsync();
        return products.Adapt<IReadOnlyList<ProductResponse>>();
    }
}
