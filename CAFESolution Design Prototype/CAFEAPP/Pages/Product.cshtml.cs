#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CAFEAPP.Models;
using CAFEAPP.DBContext;

namespace CAFEAPP.Pages
{
    [Authorize]
    public class ProductModel : PageModel
    {
        private readonly ProductsDB proDB;
        public IEnumerable<Products> productList;
        [BindProperty]
        public Products products { get; set; }
        public bool addproductbutton = false;

        public ProductModel(ProductsDB _proDB) 
        {
        proDB= _proDB;
            productList = proDB.productList();
        }
        public IActionResult OnPostUploadProduct()
        {
            proDB.uploadProduct(products);
            productList = proDB.productList();
            return Page();
        }
        public IActionResult OnGetEditProduct(int productId)
        {
            products = proDB.findProductById(productId).FirstOrDefault();
            return Page();
        }
        public IActionResult OnGetDeleteProduct(int productId)
        {
            proDB.DeleteProduct(productId);
            productList = proDB.productList();
            return Page();
        }
        public IActionResult OnPostUpdateProduct()
        {
            proDB.updateProduct(products);
            productList = proDB.productList();
            return Page();
        }
        public IActionResult OnPostAddProductButton()
        {
            addproductbutton = true;
            return Page();
        }
    }
}
