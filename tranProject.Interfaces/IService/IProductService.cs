using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.Models.DTOs;

namespace tranProject.Interfaces.IService
{
    public interface IProductService
    {
        public void AddProduct(POSTProductDTO productDTO);
        public List<GETProductDTO> getAllProducts();
    }
}
