using System;
using System.Security.Claims;

//using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ECommerce.Application.Features.Auth.Commands.Login;
using ECommerce.Domain;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Application.Services;

public interface IJWTService
{
    AuthResponse CreateToken(User user);
}

public class JwtService : IJWTService
{

    //1. Bu token'ı kim üretti ve verdi?
    public const string Issuer = "api.ecommerce";
    //2. Bu token kime verildi?
    public const string Audience = "client.ecommece";
    //3. Encrypt için kullanılacak gizli cümle:
    public const string SigningKey = "bu-anahtar-sahtedir-ve-gercekte-kodda-olmamalidir";
    //4. Son kullanma süresi:
    public const int AccessTokenMinutes = 15;

    private static readonly JsonWebTokenHandler handler = new();


    public AuthResponse CreateToken(User user)
    {
        var now = DateTime.Now;
        var expires = now.AddMinutes(AccessTokenMinutes);

        var descriptor = new SecurityTokenDescriptor()
        {
             Issuer = Issuer,
             Audience = Audience,
             IssuedAt = now,
             NotBefore = now,
             SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256),
             Expires = expires,
             Claims =  new Dictionary<string, object>
             {
                 ["sub"] = user.Id,
                 [JwtRegisteredClaimNames.Email] = user.Email,
                 [JwtRegisteredClaimNames.Name] = user.FullName,
                 [JwtRegisteredClaimNames.Birthdate] = user.BirthDate.ToString("yyyy-MM-dd"),
                 ["role"] = user.Roles,
                 //[ClaimTypes.Role] 
                 //["takim"] = user.Team
                 //["burcu"] = Yengeç

             }
        };
        var token = handler.CreateToken(descriptor);
        return new AuthResponse(token, expires);
    }
}