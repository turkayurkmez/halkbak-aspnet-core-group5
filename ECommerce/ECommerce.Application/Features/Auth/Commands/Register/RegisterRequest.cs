using System;
using ECommerce.Application.Features.Auth.Commands.Login;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands.Register;

public record RegisterRequest(string Email, string FullName, string Password, DateOnly BirthDate): IRequest<AuthResponse>;

