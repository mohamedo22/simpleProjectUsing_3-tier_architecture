using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using tranProject.BusinessLL.DTOs;
using tranProject.Interfaces.IService;
using tranProject.Models.DTOs;

namespace tranProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class ProductConteroller : ControllerBase
    {
        private readonly IProductService productService;
        private readonly ILogger<ProductConteroller> logger;
        public ProductConteroller(IProductService productService, ILogger<ProductConteroller> logger)
        {
            this.logger = logger;
            this.productService = productService;
        }

        [HttpPost("AddProduct")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddProduct(POSTProductDTO productDTO)
        {
            logger.LogInformation("Adding a new product");
            if (productDTO == null)
            {
                logger.LogError("Product data is null");
                return BadRequest("Product data is null");
            }
            productService.AddProduct(productDTO);
            logger.LogInformation("Product added successfully");
            return Ok("Product added successfully");
        }
        [HttpGet("GetAllProducts")]
        public ActionResult<List<GETProductDTO>> GetAllProducts()
        {
            logger.LogInformation("Fetching all products");
            var products = productService.getAllProducts();
            if (products == null || products.Count == 0)
            {
                logger.LogWarning("No products found");
                return NotFound("No products available");
            }
            return Ok(products);
        }
    }
}
