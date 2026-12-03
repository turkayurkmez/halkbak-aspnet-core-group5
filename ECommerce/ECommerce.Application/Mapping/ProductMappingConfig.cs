using System;
using ECommerce.Application.Reponses;
using ECommerce.Application.Requests;
using ECommerce.Domain;
using Mapster;

namespace ECommerce.Application.Mapping;

public class ProductMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
       //Karmaşık mapping işlemlerinde, yani varsayılan Adapt<> davranışının yetmediği senaryolarda kendi konfigürasyon kurallarınızı buraya yazarsınız.

       config.NewConfig<Product, ProductWithCategoryResponse>()
                      .Map(dest => dest.CategoryName, src=>src.Category != null ? src.Category.Name : string.Empty);

       config.NewConfig<CreateProductRequest, Product>()
             .Ignore(dest=> dest.Id, dest=>dest.Category!);

       config.NewConfig<UpdateProductRequest, Product>()
             .Ignore(dest=>dest.Category!);


    //    config.NewConfig<OrderItem, OrderItemDto>()
    //          .Map(dest=>dest.Total, src=>src.UnitPrice * src.Quantit);      
            
    }
}
