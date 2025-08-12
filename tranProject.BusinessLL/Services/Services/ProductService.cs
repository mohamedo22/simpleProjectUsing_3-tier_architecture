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
using tranProject.Models.DTOs;

namespace tranProject.BusinessLL.Services.CatService
{
    public class ProductService : IProductService
    {
        private readonly IProductRepo productRepo;
        private readonly IMapper mapper;

        public ProductService(IProductRepo productRepo, IMapper mapper)
        {
            this.productRepo = productRepo;
            this.mapper = mapper;
        }

        public void AddProduct(POSTProductDTO productDTO)
        {
            Product product = mapper.Map<Product>(productDTO);
            if(productDTO.Image!= null)
            {
                var imageName = Guid.NewGuid().ToString()+Path.GetExtension(productDTO.Image.FileName);
                var imagePath = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","Images",imageName);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    productDTO.Image.CopyTo(stream);
                }
                product.imageUrl = imagePath;
            }
            productRepo.AddProduct(product);
        }

        public List<GETProductDTO> getAllProducts()
        {
            var products = productRepo.getAllProducts();
            var productDTOs = mapper.Map<List<GETProductDTO>>(products);
            for (int i = 0;i < products.Count; i++)
            {
                var product = products[i];
                if (product.imageUrl != null)
                {
                    using (var stream = new FileStream(product.imageUrl, FileMode.Open))
                    {
                        var imageBytes = new byte[stream.Length];
                        stream.Read(imageBytes, 0, imageBytes.Length);
                        productDTOs[i].Image = Convert.ToBase64String(imageBytes);
                    }
                }
                var productFeedbacks = mapper.Map<List<ProductFeedBackDTO>>(product.ProductFeedBacks);
                productDTOs[i].ProductFeedBacks = productFeedbacks;
            }
            return productDTOs;
        }
    }
}
