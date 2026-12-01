using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

//Buradaki T: Sadece AppDbContext'de tanımlanan sınıflardır (Product, Category, Customer vs)
public class Repository<T>(AppDbContext db) : IRepository<T> where T : class, IEntity, new()
{

    protected AppDbContext Db {get;} = db;
    protected DbSet<T> Set = db.Set<T>();

    public async Task AddAsync(T entity) => await Set.AddAsync(entity);    

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);    

    public async Task<bool> IsExistsAsync(int id) => await Set.AnyAsync(x=>x.Id == id);  
   
    public async Task<IReadOnlyList<T>> ListAsync() => await  Set.AsNoTracking().ToListAsync();  
    
    public void Remove(T entity) => Set.Remove(entity);
    public void Update(T entity) => Set.Update(entity);
   
}
