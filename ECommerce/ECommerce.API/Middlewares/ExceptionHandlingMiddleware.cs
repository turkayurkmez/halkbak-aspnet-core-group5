using System;
using FluentValidation;

namespace ECommerce.API.Middlewares;

//Tüm middleware'ler singleton'dur.
public class ExceptionHandlingMiddleware
{

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    //private readonly DemoService _demoService;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;

    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            //Sonrasında çalışacak tüm middleware ve endpoint'leri try'a aldık:

            await _next(context);
        }
        catch (Exception ex)
        {
            //http isteğinin yaşamı boyunca ve elbette yanıt istemciye gönderilmeden önce her yerdeki hatalar buraya düşecek:
            _logger.LogError(ex, "Bir hata oluştu: {Method} {Path} {Message}", context.Request.Method, context.Request.Path,ex.Message);

            if (context.Response.HasStarted)
            {
                throw;
            }

            //istemciye gönderilen yanıt: 500 olsun
            //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            //mesajı da şöyle olsun:
            //await context.Response.WriteAsJsonAsync(new { error = "Beklenmeyen bir hata meydana geldi" });

            await WriteProblemAsync(context, ex);


        }

    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {

        /*
              catch (ValidationException ex) when (!context.Response.HasStarted)
        {
            var errors = ex.Errors.GroupBy(e => e.PropertyName)
                                  .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            _logger.LogWarning("Doğrulama hatası: {Method} {Path} -> 400 ({ErrorCount} hata) ", context.Request.Method, context.Request.Path, errors.Count);
            await Results.ValidationProblem(errors).ExecuteAsync(context);


        }
        */

        IResult result;
        switch (ex)
        {
            case ValidationException validation:
                var errors = validation.Errors.GroupBy(e => e.PropertyName)
                                 .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                _logger.LogWarning("Doğrulama hatası: {Method} {Path} -> 400 ({ErrorCount} hata) ", context.Request.Method, context.Request.Path, errors.Count);
                result =  Results.ValidationProblem(errors, title:"Doğrulama Hatası!!!");

                break;

            default:
            result = Results.Problem(statusCode:StatusCodes.Status500InternalServerError);
                break;
        }

         await result.ExecuteAsync(context);

    }
}
