using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetCategories();
}

public class CategoryService(IUnitOfWork uow) : ICategoryService
{
    public async Task<IReadOnlyList<Category>> GetCategories()
    {
        return await uow.Categories.ListAsync();
    }
}