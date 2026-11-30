using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class EFProductRepository(AppDbContext db) : IProductRepository
{
    public Task AddAsync(Product entity)
    {
        // Change Tracking sample:
        // var product = db.Products.Find(1);
        // product.Price *= 1.10m;
        // db.SaveChanges();
        throw new NotImplementedException();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategory(int id)
    {
        return await db.Products.AsNoTracking().Where(p => p.CategoryId == id).ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsByPrice(decimal min, decimal max)
    {
        return await db.Products.AsNoTracking().Where(p => p.Price >= min && p.Price <= max).ToListAsync();
    }

    public async Task<bool> IsExistsAsync(int id)
    {
        return await db.Products.AnyAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> ListAsync()
    {
        //db.Customers.Include(c=>c.Orders).ThenInclude(o=>o.Items).ThenInclude(oi=>oi.Product).ToListAsync();;
        return await db.Products.Include(p => p.Category).AsNoTracking().ToListAsync();


    }

    public async Task<IReadOnlyList<ProductSummary>> GetProductSummary()
    {
        //projeksiyon: 
        return await db.Products.Select(p => new ProductSummary(p.Id, p.Name, p.Price)).ToListAsync();
    }

    public void Remove(Product entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
