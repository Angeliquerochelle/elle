#nullable disable
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Numerics;

namespace SCC_CAFE.Classes
{
    public class SaleData
    {
        public int SaleId { get; set; }
        public string OrderNumber { get; set; }
        public string BatchCode { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; } = "All";
        public string ProductType { get; set; } = "All";
        public string FinancialType { get; set; } = "Gross";
        public string Unit { get; set; }
        public string UnitNameAndValue { get; set; }
        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public string PaymentType { get; set; } = "All";
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; } = 0;
        public decimal TotalIncome { get; set; } = 0;
        public decimal Expenses { get; set; }
        public decimal Net { get; set; }
        public decimal ProductExpenses { get; set; }
        public decimal AdditionalExpenses { get; set; }
        public int PageNumber { get; set; } = 1;  
        public int PageSize { get; set; } = 10;
        public int TotalRecord { get; set; }
        public Dictionary<string, decimal> MonthlySales { get; set; } = new Dictionary<string, decimal>();

        public DateTime? FromDate { get; set; } 
        public DateTime? ToDate { get; set; }

 
        public decimal Month1Sales { get; set; }
        public decimal Month2Sales { get; set; }
        public decimal Month3Sales { get; set; }
        public decimal Month4Sales { get; set; }
    }
}
