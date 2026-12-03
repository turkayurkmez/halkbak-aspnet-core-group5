using System;
using ECommerce.Application.Reponses;
using MediatR;

namespace ECommerce.Application.Requests;

/*
{
  "name": "",
  "sku": "",
  "price": 1,
  "stock": 1,
  "categoryId": 1

}
*/
public record CreateProductRequest(string Name, string Sku, decimal Price, int Stock, int CategoryId): IRequest<ProductResponse>;

