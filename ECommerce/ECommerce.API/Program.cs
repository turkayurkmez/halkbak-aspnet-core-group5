using System.Text;
using System.Text.Json.Serialization;
using ECommerce.API.Authorization;
using ECommerce.API.Middlewares;
using ECommerce.API.OpenApi;
using ECommerce.API.Options;
using ECommerce.Application.Extensions;
using ECommerce.Application.Services;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;


Log.Logger = new LoggerConfiguration().WriteTo.Console()
                                              .CreateBootstrapLogger();


var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration)=> {
    configuration.ReadFrom.Configuration(context.Configuration)
                 .ReadFrom.Services(services)
                 .Enrich.FromLogContext();
    });

// Add services to the container.
// Bir httpRequest'in gerek duyduğu tüm nesneleri burada kofigüre eder ve "çantaya eklersiniz."
// Yani, teknik olarak HttpContext nesnesinin erişmesi gereken nesneleri burada ekiyorsunuz
builder.Services.AddControllers()
                .AddJsonOptions(option =>
                {
                    option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                     
                });

//REST: REpresentational State Transfer
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(bearer =>
                {
                    bearer.MapInboundClaims = false;
                    bearer.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                       ValidateIssuer =true,
                       ValidIssuer = JwtService.Issuer,
                       ValidateAudience = true,
                       ValidAudience = JwtService.Audience,
                       ValidateIssuerSigningKey = true,
                       IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.SigningKey)),
                       ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                       ValidateLifetime = true,
                       RoleClaimType = "role"  
                    };
                });

builder.Services.AddAuthorization(option =>
{
   option.AddPolicy("Admin", policy=>policy.RequireAuthenticatedUser()
                                           .RequireClaim("role")
                                           .RequireRole("Admin")                                        
                                           );

   option.AddPolicy("MinimumAge18", policy=>policy.AddRequirements(new MinimumAgeRequirement(18)));
                                           
          
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();


//appSettings.json içindeki Shop bölümünün değerlerini oku!!!
builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection(ShopOptions.SectionName));
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
    options.AddOperationTransformer<AuthorizeOperationTransformer>();
});


//builder.Services.AddScoped<CreateProductCommandHandler>();
//buradaki kalabalığı, Application ve Infrastructure katmanlarına ayırdık:
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);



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


app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
app.MapGet("/ping", () => Results.Ok(new { durum = "Her şey yolunda" }));
app.MapGet("/error", () => { throw new NotImplementedException(); });

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options=>options.WithTitle("ECommerce API")
                                              .AddPreferredSecuritySchemes("Bearer")
    );

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

   await DbSeeder.SeedData(db);
}

app.Run();
