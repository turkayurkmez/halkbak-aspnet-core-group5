using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<Product> Create(CreateProductRequest request);
    Task<Product?> GetProductAsync(int id);
    Task<IReadOnlyList<Product>> GetProductsAsync();

    Task<IReadOnlyList<ProductSummary>> GetProductSummariesAsync();

    Task<IReadOnlyList<Product>> GetProductsWithCategory(int categoryId);

    Task Update(Product product);
}
