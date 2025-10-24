
namespace OrderService.Models
{
    public class Order
    {
        public int Id { get; set; }           // Sipariş ID
        public int ProductId { get; set; }    // Hangi ürün
        public int Quantity { get; set; }     // Kaç adet
    }
}
