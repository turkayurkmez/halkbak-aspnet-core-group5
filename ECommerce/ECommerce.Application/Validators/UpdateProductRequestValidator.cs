using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using FluentValidation;

namespace ECommerce.Application.Validators;

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator(IUnitOfWork uow)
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

        RuleFor(r => r.CategoryId)
               .MustAsync(async (id, _) => await uow.Categories.IsExistsAsync(id))
               .WithMessage("Belirttiğiniz kategori bulunamadı");

        string pattern = "^[A-Z0-9-]{4,20}$";

        RuleFor(r => r.Sku)
              .NotEmpty().WithMessage("SKU zorunludur")
              .Matches(pattern)
              .WithMessage("SKU yalnızca büyük harf, sayı ve '-' içerebilir. Ayrıca 4-20 karakter olmalıdır");
    }
}
