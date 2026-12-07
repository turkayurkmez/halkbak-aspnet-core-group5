using System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ECommerce.API.OpenApi;

/*
  1. Bu sınıf, belge düzeyinde (OpenApi) Bearer şemasını ekleyeceğiz. Scalar bu şemayı görünce "Authentication" 
     bölümünde token input'unu açar
*/
public class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider schemes) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        if (!(await schemes.GetAllSchemesAsync()).Any(s=>s.Name =="Bearer"))
        {
            return;
        }

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                 Type = SecuritySchemeType.Http,
                 Scheme="bearer",
                 BearerFormat="JWT"
            }
        };
    }
}
//[Authorize] taşıyan ve elbette [AllowAnonymous] taşımayan endpoint'lere güvenlik gereksinimi (requirement) ekler.
public class AuthorizeOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
         var metadata = context.Description.ActionDescriptor.EndpointMetadata;
         var requiresAuth = metadata.OfType<IAuthorizeData>().Any() &&
                            !metadata.OfType<IAllowAnonymous>().Any();
      
         if (!requiresAuth || context.Document is null)
         {
            return Task.CompletedTask;
         }

         operation.Security ??= [];
         operation.Security.Add(new OpenApiSecurityRequirement
         {
           [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []    
         });

         return Task.CompletedTask;


    }
}
