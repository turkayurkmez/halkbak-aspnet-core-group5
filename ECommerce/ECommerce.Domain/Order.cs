using System;

namespace ECommerce.Domain;

public class Order :IEntity
{
   public int Id { get; set; }
   public int CustomerId { get; set; }

   public DateTime CreatedAt { get; set; }
   
   public virtual List<OrderItem> Items { get; set; } = [];

   public virtual Customer? Customer { get; set; }

   public decimal CalculateTotal()
   {
      var total = Items.Sum(i=>i.Quantit * i.UnitPrice);
      var totalQuantity = Items.Sum(i=>i.Quantit);
      var bulkDiscount = .9M;

      return totalQuantity >= 10 ? total * bulkDiscount : total; 
   }
}
