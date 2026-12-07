using System;
using ECommerce.Application.Behaviors;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Mapping;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;
using ECommerce.Application.Validators;
using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<NotificationService>();
        services.AddSingleton<INotificationChannel, SMSNotification>();
        services.AddSingleton<INotificationChannel, EmailNotification>();
        services.AddSingleton<INotificationChannel, WhatsAppNotification>();
        services.AddScoped<ICategoryService, CategoryService>();
        //Sadece 1 tane assembly içindeki sınıfı verin. Geri kalanını kütüphane kendisi bulsun. 
        services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

        // TypeAdapterConfig.GlobalSettings.Default.RequireDestinationMemberSource(true);
        // TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMappingConfig).Assembly);
        // services.AddMapster();
        // TypeAdapterConfig.GlobalSettings.Compile();

        services.AddMediatR(config =>
        {
           config.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>(); 
           config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddSingleton<UserService>(); //fake user servisi eklendi.
        services.AddScoped<IJWTService, JwtService>();

        return services;
    }
}
