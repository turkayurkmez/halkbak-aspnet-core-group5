using System;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryRequest(string Name) : IRequest<CategoryResponse>;

public record CategoryResponse(int Id, string Name);

