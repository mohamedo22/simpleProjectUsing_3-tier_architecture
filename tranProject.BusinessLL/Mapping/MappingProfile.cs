using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.DAL.Models;
using tranProject.BusinessLL.DTOs;
using tranProject.Models.DTOs;
using tranProject.Models.Models;
namespace tranProject.BusinessLL.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<POSTUserDTO,User>();
            CreateMap<POSTUserDTO, Admin>();
            CreateMap<Product, POSTProductDTO>();
            CreateMap<Product, GETProductDTO>();
            CreateMap<POSTProductDTO, Product>();
            CreateMap<Category, CategoryDTO>();
            CreateMap<CategoryDTO, Category>();
            CreateMap<ProductFeedBack, ProductFeedBackDTO>();
            CreateMap<ProductFeedBackDTO, ProductFeedBack>();
        }
    }
}
