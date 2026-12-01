using System.Diagnostics;
using System.Text.Json.Serialization;
using ECommerce.API;
using ECommerce.API.Middlewares;
using ECommerce.API.Options;
using ECommerce.Application.Contracts;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;
using ECommerce.Application.Validators;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
// Bir httpRequest'in gerek duyduğu tüm nesneleri burada kofigüre eder ve "çantaya eklersiniz."
// Yani, teknik olarak HttpContext nesnesinin erişmesi gereken nesneleri burada ekiyorsunuz
builder.Services.AddControllers()
                .AddJsonOptions(option =>
                {
                    option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                     
                });
//appSettings.json içindeki Shop bölümünün değerlerini oku!!!
builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection(ShopOptions.SectionName));
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddSingleton<INotificationChannel, SMSNotification>();
builder.Services.AddSingleton<INotificationChannel, EmailNotification>();
builder.Services.AddSingleton<INotificationChannel, WhatsAppNotification>();


builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
builder.Services.AddScoped<ICategoryService,CategoryService>();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(option=>option.UseSqlite(connectionString));

//Sadece 1 tane assembly içindeki sınıfı verin. Geri kalanını kütüphane kendisi bulsun. 
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

var app = builder.Build(); //bu satır çantanın fermuarını çektiğiniz satırdır.


var currency = builder.Configuration["Shop:Currency"];
app.Logger.LogInformation("!!!!BİLGİ!!!! Para birimi: {currency} ",currency);

// app.Use(async (context, next) =>
// {
//     //next çağrılmadan önce; bu middleware'in çalıştığını söyle:
//     app.Logger.LogInformation("Logging için middleware'e istek geldi...");
//     await next(context);
//     //next çağrıldıktan sonra: response oluştu demektir.
//     app.Logger.LogInformation("Gelen istek: {Method} {Path} -> dönen response: {StatusCode}",
//                             context.Request.Method, context.Request.Path, context.Response.StatusCode);

// });
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

// app.Use(async (context, next) =>
// {
//     //next çağrılmadan önce: timer'ı başlat!
//     var stopWatch = Stopwatch.StartNew();
//     app.Logger.LogInformation("İstek şimdi zaman ölçme middleware'inde ve kronometre başladı!");

//     await next(context);


//     stopWatch.Stop();
//     //next çağrıldıktan sonra: response oluştu demektir.
//     app.Logger.LogInformation("Yanıt, {ms} milisaniyede oluştu.",stopWatch.ElapsedMilliseconds);

// });




// Configure the HTTP request pipeline.
app.MapGet("/ping", () => Results.Ok(new { durum = "Her şey yolunda" }));
app.MapGet("/error", () => { throw new NotImplementedException(); });

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

   await DbSeeder.SeedData(db);
}

app.Run();
