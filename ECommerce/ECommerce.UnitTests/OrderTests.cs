using ECommerce.Domain;
using FluentAssertions;

namespace ECommerce.UnitTests;

public class OrderTests
{
    [Fact]
    public void Siparislerin_Toplam_Tutari_Hesaplanir()
    {
        //AAA
        //Arrange:
        var quantity = 5;
        var price = 10M;

        Order order = new Order { Items = [new OrderItem { ProductId = 1, Quantit = quantity, UnitPrice = price }] };

        //Act:
        decimal total = order.CalculateTotal();

        total.Should().Be(50M);

    }
    [Fact]
    public void Siparis_Toplami_Adet_Ve_Fiyat_Carpimidir()
    {
        //Arrange:
        var quantity = 7;
        var price = 100M;

        Order order = new Order { Items = [new OrderItem { ProductId = 1, Quantit = quantity, UnitPrice = price }] };
        //Act:
        decimal total = order.CalculateTotal();

        var expected = quantity * price;
        //Assert:
        total.Should().Be(expected);

    }

    [Fact]
    public void Sipariste_en_az_on_adet_urun_varsa_yuzde_on_indirim_yapilir()
    {
         Order order = new Order { Items = [new OrderItem { ProductId = 1, Quantit = 10, UnitPrice = 100 }] };

         var total = order.CalculateTotal();

         total.Should().Be(900);
    }
}
