using System;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(r => r.Name).NotEmpty()
                          .WithMessage("Ad alanı zorunludur")
                          .MaximumLength(200)
                          .WithMessage("Ürün adı en fazla 200 karakter olabilir")
                          .MinimumLength(2)
                          .WithMessage("En az iki karakter olmalı");

        RuleFor(r => r.Price).GreaterThan(0)
                           .WithMessage("Fiyat pozitif tam sayı olmalıdır");


        RuleFor(r => r.Stock).GreaterThanOrEqualTo(0)
                           .WithMessage("Stok değeri negatif olamaz");

    }

}
