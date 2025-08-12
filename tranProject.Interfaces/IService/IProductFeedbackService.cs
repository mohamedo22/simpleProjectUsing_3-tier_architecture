using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;

namespace tranProject.Interfaces.IService
{
    public interface IProductFeedbackService
    {
        public void AddProductFeedback(ProductFeedBackDTO productFeedBack);
        public void RemoveProductFeedback(int id);
        public List<ProductFeedBackDTO> GetProductFeedbacks(int productId);
    }
}
