using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using tranProject.BusinessLL.DTOs;
using tranProject.Interfaces.IService;

namespace tranProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductFeedbackController : ControllerBase
    {
        private readonly IProductFeedbackService productFeedbackService;
        public ProductFeedbackController(IProductFeedbackService productFeedbackService)
        {
            this.productFeedbackService = productFeedbackService;
        }
        [HttpPost("AddProductFeedback")]
        public IActionResult AddProductFeedback(ProductFeedBackDTO productFeedBackDTO)
        {
            if (productFeedBackDTO == null)
            {
                return BadRequest("Product feedback data is null");
            }
            productFeedbackService.AddProductFeedback(productFeedBackDTO);
            return Ok("Product feedback added successfully");
        }
        [HttpGet("{id}")]
        public ActionResult<List<ProductFeedBackDTO>> GetAllProductFeedbacks(int id)
        {
            var feedbacks = productFeedbackService.GetProductFeedbacks(id);
            return Ok(feedbacks);
        }
    }
}
