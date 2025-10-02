#nullable disable
using Microsoft.AspNetCore.Mvc;

namespace SCC_CAFE.Classes
{
	public class Products
	{
		public int ProductId { get; set; }
		public string ProductName { get; set; }
		public string ProductType { get; set; }

        public string BatchCode { get; set; }
        public string Month {  get; set; }

		public int Quantity { get; set; }
        public string Unit { get; set; }
		public string UnitValue { get; set; }
		public decimal Price { get; set; }
		public decimal Expenses { get; set; }
        public string SelectedOptionType { get; set; }

        public string OtherOptionType { get; set; }
        public string SelectedOptionUnit { get; set; }

        public string OtherOptionUnit { get; set; }
        public string SelectedOptionName { get; set; }
        public string OtherOptionName { get; set; }
        public int SoldProducts { get; set; }
        public List<Products> ProductList { get; set; }
        public DateTime CreatedDate { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public string AlcoholPercentage { get; set; }

        public string SelectedOptionExpensesType {  get; set; }

    }
}
