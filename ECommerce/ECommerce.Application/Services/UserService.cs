using System;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

/// <summary>
/// Fake user service. Veritabanı kullanmadığımız için basitçe yeni kullanıcı ekleme ve sözde (pseudo) doğrulama için bu palavra
/// nesneyi oluşturduk.
/// </summary>
public class UserService
{
    private List<User> users = new()
    {
        new(){ Id=1, Email="admin@shop.local", Password="Pass!123", FullName="Yönetici", BirthDate= new DateOnly(1980,01,01), Roles = [Roles.Admin] },
        new(){ Id=2, Email="cansu@shop.local", Password="Pass!123", FullName="Cansu Zengin", BirthDate= new DateOnly(1995,01,01), Roles = [Roles.Customer] },
        new(){ Id=3, Email="emre@shop.local", Password="Pass!123", FullName="Emre Can", BirthDate= new DateOnly(2010,01,01), Roles = [Roles.Customer] }

    };

    /// <summary>
    /// Pseudo login fonksiyonu
    /// </summary>
    /// <param name="email">Eposta</param>
    /// <param name="password">Şifre</param>
    /// <returns>User</returns>
    public User? ValidateUser(string email, string password)
    {
        return users.FirstOrDefault(u=>u.Email == email && u.Password == password);
    }

    public void AddUser(User user)
    {
        user.Id = users.Max(u=>u.Id)  + 1;
        users.Add(user);
    }
}
