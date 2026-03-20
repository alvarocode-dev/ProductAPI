using Microsoft.AspNetCore.Mvc;
using ProductAPI.Models;
using System.Linq;

namespace ProductAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private static List<Product>
 products = new List<Product>();

        [HttpGet]

        public IActionResult Get()
        {
    
            return Ok(products);
        }
        [HttpPost]
        public IActionResult
Create(Product product)
        {
            products.Add(product);
            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult Uptade(int id, Product uptadedProduct)
        {
            var product =
        products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound("Produto não encontrado");

                product.Name = uptadedProduct.Name;
                product.Price = uptadedProduct.Price;

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product =
        products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound("Produto não encontrado");

            products.Remove(product);

            return Ok("Produto removido com sucesso");
        }
    }
}
