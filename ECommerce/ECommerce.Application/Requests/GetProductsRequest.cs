using System;
using ECommerce.Application.Reponses;
using MediatR;

namespace ECommerce.Application.Requests;

public record GetProductsRequest() : IRequest<IReadOnlyList<ProductResponse>>;
