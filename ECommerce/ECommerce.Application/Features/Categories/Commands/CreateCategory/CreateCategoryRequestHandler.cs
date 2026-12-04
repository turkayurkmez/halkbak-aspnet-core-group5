using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryRequestHandler(IUnitOfWork uow) : IRequestHandler<CreateCategoryRequest, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = request.Adapt<Category>();
        await uow.Categories.AddAsync(category);
        await uow.SaveChangesAsync();
        return category.Adapt<CategoryResponse>();
    }
}
