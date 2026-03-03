using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarcodeScannerApi.Data;
using BarcodeScannerApi.Models;

namespace BarcodeScannerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL PRODUCTS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        // ✅ GET BY BARCODE
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            barcode = barcode.Trim();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Barcode.Trim() == barcode);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        // ✅ CREATE PRODUCT
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }

        // ✅ UPDATE PRODUCT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Product not found");

            product.ProductName = updatedProduct.ProductName;
            product.Barcode = updatedProduct.Barcode;
            product.Price = updatedProduct.Price;

            await _context.SaveChangesAsync();

            return Ok(product);
        }

        // ✅ DELETE PRODUCT
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Product not found");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok("Deleted successfully");
        }
    }
}