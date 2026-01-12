using Faskart.Context;
using Faskart.ViewModels.ProductViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Faskart.Controllers
{
    public class ShopController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var products = _context.Products.Select(product=>new ProductGetVM()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Weight = product.Weight,
                Price = product.Price,
                ImageUrl = product.ImageUrl
            }).ToList();
            return View(products);
        }
    }
}
