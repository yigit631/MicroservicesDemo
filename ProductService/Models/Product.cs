
namespace ProductService.Models
{
    public class Product
    {
        public int Id { get; set; }          // Ürün ID
        public string Name { get; set; } = string.Empty; // Ürün adı
        public decimal Price { get; set; }   // Fiyat
        public int Stock { get; set; }       // Stok adedi
    }
}
