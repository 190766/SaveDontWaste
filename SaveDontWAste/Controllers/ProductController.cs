 using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService ProductService;
        private readonly IProductRepo ProductRepo; 

        public ProductController(IProductService productService, IProductRepo productRepo)
        {
          this.ProductService = productService;
             this.ProductRepo = productRepo;
        }
        [HttpPost("createyourproduct")]
        public async Task<IActionResult> CreateProduct(string name, string description , int stock , IFormFile formFile)
        {
            try
            {
              var result = await ProductRepo.AddProductAsync(name, description,  stock, formFile);
                if (result)
                {
                    return Ok("Product added successfully.");
                }
                else
                {
                    return BadRequest("Failed to add product.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
        [HttpDelete("deleteproductByid")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                await ProductRepo.DeleteProductByAsync(id);
                return Ok("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("getallproducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await ProductRepo.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("getprodtctbyid")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await ProductRepo.GetProductByIdAsync(id);
                if (product != null)
                {
                    return Ok(product);
                }
                else
                {
                    return NotFound("Product not found.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
        [HttpPost("addproduct")]
        public async Task<IActionResult> AddProductByObject([FromBody] ECO.CORE.ENTITY.Product product)
        {
            try
            {
                await ProductRepo.AddProductByAsync(product);
                return Ok("Product added successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("Deleteby:{name}")]
        public async Task<IActionResult> DeleteProductById(int id)
        {
            try
            {
                await ProductRepo.DeleteProductByAsync(id);
                return Ok("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ECO.CORE.ENTITY.Product updatedProduct , IFormFile formFile)
        {
            try
            {
                var existingProduct = await ProductRepo.GetProductByIdAsync(id);
                if (existingProduct == null)
                {
                    return NotFound("Product not found.");
                }
                // Update the properties of the existing product
                existingProduct.Name = updatedProduct.Name;
                existingProduct.Description = updatedProduct.Description;
                 
                existingProduct.Stock = updatedProduct.Stock;
                existingProduct.Category = updatedProduct.Category;
                existingProduct.Id = updatedProduct.Id;
                existingProduct.ImageData = updatedProduct.ImageData;
                await ProductRepo.AddProductByAsync(existingProduct);
                return Ok("Product updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
