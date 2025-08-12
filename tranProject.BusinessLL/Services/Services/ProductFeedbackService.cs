using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.DAL.Models;
using tranProject.Interfaces.IRepo;
using tranProject.Interfaces.IService;

namespace tranProject.BusinessLL.Services.CatService
{
    public class ProductFeedbackService : IProductFeedbackService
    {
        private readonly IProductFeedbackRepo productFeedbackRepo;
        private readonly IMapper mapper;
        public ProductFeedbackService(IProductFeedbackRepo productFeedbackRepo,IMapper mapper)
        {
            this.productFeedbackRepo = productFeedbackRepo;
            this.mapper = mapper;
        }

        public void AddProductFeedback(ProductFeedBackDTO productFeedBack)
        {
             var feedback = mapper.Map<ProductFeedBack>(productFeedBack);
             productFeedbackRepo.AddProductFeedback(feedback);
        }

        public List<ProductFeedBackDTO> GetProductFeedbacks(int productId)
        {
            var feedbacks = productFeedbackRepo.GetProductFeedbacks(productId);
            if (feedbacks == null || !feedbacks.Any())
            {
                throw new KeyNotFoundException($"No feedback found for product with ID {productId}");
            }
            return mapper.Map<List<ProductFeedBackDTO>>(feedbacks);
        }

        public void RemoveProductFeedback(int id)
        {
            productFeedbackRepo.RemoveProductFeedback(id);
        }
    }
}
