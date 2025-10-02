#nullable disable
namespace SCC_CAFE.Services
{
    public class SaleDataSelectedValue
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string ProductName { get; set; }

        public string BatchCode { get; set; }
        public string ProductType { get; set; }
        public string PaymentType { get; set; }
        public string FinancialType { get; set; } 
        public string Unit { get; set; } 
        public string UnitValue { get; set; } 

        public int totalCount { get; set; }
        public int totalPages { get; set; }

    }
}
