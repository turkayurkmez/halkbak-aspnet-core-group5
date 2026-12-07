using System;
using ECommerce.Application.Features.Auth.Commands.Login;
using ECommerce.Application.Services;
using ECommerce.Domain;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public class RegisterRequestHandler(UserService userService, IJWTService jwtService) : IRequestHandler<RegisterRequest, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterRequest request, CancellationToken cancellationToken)
    {
        var user = request.Adapt<User>();
        userService.AddUser(user);
        return await Task.FromResult(jwtService.CreateToken(user));
    }
}
