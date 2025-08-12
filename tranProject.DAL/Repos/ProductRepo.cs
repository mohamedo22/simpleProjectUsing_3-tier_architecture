using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.DAL.dbcontext;
using tranProject.DAL.Models;
using tranProject.Interfaces.IRepo;

namespace tranProject.DAL.Repos
{
    public class ProductRepo : IProductRepo
    {
        private readonly appdbcontext appdbcontext;

        public ProductRepo(appdbcontext appdbcontext)
        {
            this.appdbcontext = appdbcontext;
        }

        public void AddProduct(Product product)
        {
            appdbcontext.Products.Add(product);
            appdbcontext.SaveChanges();
        }

        public List<Product> getAllProducts()
        {
            var products = appdbcontext.Products.Include(pf=> pf.ProductFeedBacks)
                                                .ToList();
            return products;
        }
    }
}
