using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Domain;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class UpdateProductCommandHandler(IUnitOfWork uow) : IRequestHandler<UpdateProductRequest>
{
    public async Task Handle(UpdateProductRequest request, CancellationToken cancellationToken)
    {
       var product = request.Adapt<Product>();
       if (!await uow.Products.IsExistsAsync(product.Id))
       {
           throw new Exception("Ürün bulunamadı"); 
       }
       uow.Products.Update(product);
       await uow.SaveChangesAsync();

    }
}
