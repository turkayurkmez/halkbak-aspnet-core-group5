using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private IProductRepository? _products;
    public IProductRepository Products => _products ?? new EFProductRepository(db);

    private IRepository<Category>? _categories;
    public IRepository<Category> Categories => _categories ?? new Repository<Category>(db);


    private IRepository<Customer>? _customer;
    public IRepository<Customer> Customers => _customer ?? new Repository<Customer>(db);

    public void Dispose()
    {
        db.Dispose();
    }

    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Db kaydı sırasında bir hata oluştu:", ex);
        }
    }
}
