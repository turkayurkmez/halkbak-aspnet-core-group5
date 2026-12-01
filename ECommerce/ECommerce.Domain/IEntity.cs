using System;

namespace ECommerce.Domain;

public interface IEntity
{
   //Bu interface'in yek amacı, Entity'leri işaretlemektir.
   //Marker interface.
   int Id { get; set; }
}
