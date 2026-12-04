using System;
using FluentValidation;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(c=>c.Name)
               .NotEmpty()
               .WithMessage("Kategori adını boş bırakamazsınız")
               .MinimumLength(2)
               .WithMessage("Kategori adı en az 2 karakter olmalı");

               
    }

}
