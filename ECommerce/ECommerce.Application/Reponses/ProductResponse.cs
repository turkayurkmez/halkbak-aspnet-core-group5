using System;
using MediatR;

namespace ECommerce.Application.Reponses;

public record ProductResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId) ;

