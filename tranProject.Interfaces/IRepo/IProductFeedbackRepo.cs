using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.DAL.Models;

namespace tranProject.Interfaces.IRepo
{
    public interface IProductFeedbackRepo
    {
        public void AddProductFeedback(ProductFeedBack productFeedBack);
        public void RemoveProductFeedback(int id);
        public List<ProductFeedBack> GetProductFeedbacks(int productId);
    }
}
