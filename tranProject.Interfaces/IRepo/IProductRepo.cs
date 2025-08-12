using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.DAL.Models;

namespace tranProject.Interfaces.IRepo
{
    public interface IProductRepo
    {
        public void AddProduct(Product product);
        public List<Product> getAllProducts();
    }
}
