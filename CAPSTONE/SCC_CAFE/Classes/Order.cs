#nullable disable
using System.Numerics;
namespace SCC_CAFE.Classes
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public int OrderNumber { get; set; }
        public string ProductType { get; set; }

        public string BatchCode { get; set; }

        public string AlcoholPercentage { get; set; }
        public string ProductVariant { get; set; }
        public string ProductUnit { get; set; }
        public string ProductUnitValue { get; set; }
        public int ProductQuantity { get; set; }
        public string Additional {  get; set; }
        public int AdditionalQuantity { get; set; }
        public decimal ProductPrice { get; set; }
        public decimal AdditionalProductPrice { get; set; }

        public string AdditionalBatchCode { get; set; }
        public string ModePayment { get; set; }
        public string AdditionalUnit { get; set; }
        public string AdditionalUnitValue { get; set; }
    }
}
