using System;

namespace ECommerce.Domain;

public class User : IEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }

    public string[] Roles { get; set; } = [];
}

public class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";   
}
