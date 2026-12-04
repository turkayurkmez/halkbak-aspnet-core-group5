using System;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public record LoginRequest(string Email, string Password) : IRequest<AuthResponse> ;

public record AuthResponse(string Token, DateTime expires);