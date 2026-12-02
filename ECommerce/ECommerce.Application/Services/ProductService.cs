using ECommerce.Application.Contracts;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using ECommerce.Domain;
using Mapster;

namespace ECommerce.Application.Services;

public class ProductService(IUnitOfWork uow) : IProductService
{


    public async Task<IReadOnlyList<Product>> GetProductsAsync()
    {
        return await uow.Products.ListAsync();

    }

    public async Task<Product?> GetProductAsync(int id)
    {

        return await uow.Products.GetByIdAsync(id);
    }

    public async Task<Product> Create(CreateProductRequest request)
    {
        // var product = new Product
        // {
        //     CategoryId = request.CategoryId,
        //     Name = request.Name,
        //     Price = request.Price,
        //     Sku = request.Sku,
        //     Stock = request.Stock
        // };

        var product = request.Adapt<Product>();
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsync();
        return product;
    }

    public async Task<IReadOnlyList<ProductSummary>> GetProductSummariesAsync()
    {
        return await uow.Products.GetProductSummary();
    }

    public async Task<IReadOnlyList<ProductWithCategoryResponse>> GetProductsWithCategory(int categoryId)
    {
        var products = await uow.Products.GetProductsByCategory(categoryId);
        // var result = products.Select(p=> new ProductWithCategoryResponse(Id: p.Id, Name:p.Name, 
        //                                                                  Sku:p.Sku, Price:p.Price,Stock:p.Stock, 
        //                                                                  CategoryName: p.Category?.Name ?? string.Empty))
        //                      .ToList();

        var result = products.Adapt<IReadOnlyList<ProductWithCategoryResponse>>();
        return result;
    }

    public async Task Update(Product product)
    {
        uow.Products.Update(product);
        await uow.SaveChangesAsync();
    }
}
