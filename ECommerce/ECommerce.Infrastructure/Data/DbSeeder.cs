using System;
using ECommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public class DbSeeder
{
   public static async Task SeedData(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Categories.AnyAsync())
        {
            var electronic = new Category{ Name ="Elektronik"};
            var clothing = new Category{ Name = "Giyim"};
            var books = new Category{ Name ="Kitap"};

            db.Categories.AddRange(electronic, clothing, books);

            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product{ Name ="Bluetooth Mouse", Price=2000, CategoryId= electronic.Id, Sku="ELK-001", Stock=100},
                new Product{ Name ="Kot pantolon", Price=1500, CategoryId= clothing.Id, Sku="GYM-001", Stock=100},
                new Product{ Name ="Denizler Altında 20.000", Price=2000, CategoryId= books.Id, Sku="KTP-001", Stock=100}
            );

        }


        
      await  db.SaveChangesAsync();
    }
}
