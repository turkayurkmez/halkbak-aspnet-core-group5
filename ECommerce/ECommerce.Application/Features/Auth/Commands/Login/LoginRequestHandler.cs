using System;
using ECommerce.Application.Services;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginRequestHandler(UserService userService, IJWTService jwtService) : IRequestHandler<LoginRequest, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = userService.ValidateUser(request.Email,request.Password);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Kullanıcı adı veya şifre yanlış");
        }

        // TODO 1. Burada Token üretilmeli. Ama ortak token!!!! Yani, hem burası hem de "Kayıt ol" butonuna basıldığında token 
        // üretilmeli.
        await Task.CompletedTask;
        return jwtService.CreateToken(user);
    }
}
