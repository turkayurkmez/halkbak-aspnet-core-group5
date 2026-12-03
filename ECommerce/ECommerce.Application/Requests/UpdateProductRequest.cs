using System;
using MediatR;

namespace ECommerce.Application.Requests;

public record UpdateProductRequest(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId) : IRequest ; 

