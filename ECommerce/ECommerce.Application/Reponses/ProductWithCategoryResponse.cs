using System;

namespace ECommerce.Application.Reponses;

public record ProductWithCategoryResponse(int Id, string Name, string Sku, decimal Price, int Stock, string CategoryName );

   /*
      "id": 2,
    "name": "Kot pantolon",
    "sku": "GYM-001",
    "price": 1500,
    "stock": 100,
    "categoryName: "Giyim"
   */

   


