using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class EFProductRepository(AppDbContext db) : Repository<Product>(db), IProductRepository
{

    //Tüm tablolarda ortak olduğu için, tekrar eden fonksiyonları generic Repository içine taşıdık:
    // public async Task<Product?> GetByIdAsync(int id)
    // {
    //     return await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    // }

    public async Task<IReadOnlyList<Product>> GetProductsByCategory(int id)
    {
        return await db.Products.AsNoTracking().Include(p=>p.Category).Where(p => p.CategoryId == id).ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsByPrice(decimal min, decimal max)
    {
        return await db.Products.AsNoTracking().Where(p => p.Price >= min && p.Price <= max).ToListAsync();
    }   

    public async Task<IReadOnlyList<ProductSummary>> GetProductSummary()
    {
        //projeksiyon: 
        return await db.Products.Select(p => new ProductSummary(p.Id, p.Name, p.Price)).ToListAsync();
    }


}
