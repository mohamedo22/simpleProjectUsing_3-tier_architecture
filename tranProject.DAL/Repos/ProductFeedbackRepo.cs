using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.DAL.dbcontext;
using tranProject.DAL.Models;
using tranProject.Interfaces.IRepo;

namespace tranProject.DAL.Repos
{
    public class ProductFeedbackRepo : IProductFeedbackRepo
    {
        private readonly appdbcontext context;
        public ProductFeedbackRepo(appdbcontext context)
        {
            this.context = context;
        }

        public void AddProductFeedback(ProductFeedBack productFeedBack)
        {
            if (productFeedBack == null)
            {
                throw new ArgumentNullException(nameof(productFeedBack), "Product feedback cannot be null");
            }
            context.ProductFeedBacks.Add(productFeedBack);
            context.SaveChanges();
        }

        public void RemoveProductFeedback(int id)
        {
            var feedback = context.ProductFeedBacks.FirstOrDefault(f => f.ProductFeedBackId == id);
            if (feedback == null)
            {
                throw new KeyNotFoundException($"Product feedback with ID {id} not found");
            }
            context.ProductFeedBacks.Remove(feedback);
            context.SaveChanges();

        }

        public List<ProductFeedBack> GetProductFeedbacks(int productId)
        {
            if (productId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(productId), "Product ID must be greater than zero");
            }
            var feedbacks = context.ProductFeedBacks.Where(f => f.ProductId == productId).ToList();
            if (feedbacks == null || !feedbacks.Any())
            {
                throw new KeyNotFoundException($"No feedback found for product with ID {productId}");
            }
            return feedbacks;

        }
    }
}
