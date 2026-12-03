using ECommerce.Application.Contracts;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<Product> Create(CreateProductRequest request);
    Task<Product?> GetProductAsync(int id);
    Task<IReadOnlyList<Product>> GetProductsAsync();

    Task<IReadOnlyList<ProductSummary>> GetProductSummariesAsync();

    Task<IReadOnlyList<ProductWithCategoryResponse>> GetProductsWithCategory(int categoryId);

    Task Update(Product product);

    /*
    Uygulama ürün nesnesiyle ilgili her yeni özellik geliştirdiğinde,  buraya fonksiyon eklenecek.
    */
}
