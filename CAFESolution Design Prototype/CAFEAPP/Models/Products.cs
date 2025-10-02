#nullable disable
namespace CAFEAPP.Models
{
    public class Products
    {

        public int productId { get; set; }
        public string productName { get; set; }
        public string productType { get; set; }
        public string productUnit { get; set; }
        public int productStocks { get; set; }
        public decimal productPrice { get; set; }
    }
}
