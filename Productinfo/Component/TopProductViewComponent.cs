using Microsoft.AspNetCore.Mvc;
using Productinfo.Models;

namespace Productinfo.Component
{
    public class TopProductViewComponent : ViewComponent
    {
        private static readonly List<Product> data = [
            new Product { Id = 1, Name = "Laptop", Description = "A high-performance laptop", Price = 999.99m, Stock = "In Stock" },
            new Product { Id = 2, Name = "Smartphone", Description = "A latest model smartphone", Price = 699.99m, Stock = "In Stock" },
            new Product { Id = 3, Name = "Headphones", Description = "Noise-cancelling headphones", Price = 199.99m, Stock = "Out of Stock" },
            new Product { Id = 4, Name = "Smartwatch", Description = "A smartwatch with various features", Price = 299.99m, Stock = "In Stock" },
            new Product { Id = 5, Name = "Tablet", Description = "A lightweight tablet", Price = 399.99m, Stock = "In Stock" }
        ];
        public IViewComponentResult Invoke()
        {
            var items = data.Take(3).ToList();

            return View(items);
        }
    }
}
