using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.BusinessLL.IRepo;
using tranProject.DAL.dbcontext;
using tranProject.DAL.Models;

namespace tranProject.DAL.Repos
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly appdbcontext appdbcontext;
        private readonly IMapper mapper;

        public CategoryRepo(appdbcontext appdbcontext, IMapper mapper)
        {
            this.appdbcontext = appdbcontext;
            this.mapper = mapper;
        }

        public void AddCategory(Category category)
        {
            appdbcontext.Categories.Add(category);
            appdbcontext.SaveChanges();
        }

        public (bool, string) DeleteCategory(int id)
        {
            Category? category = appdbcontext.Categories.Include(p=> p.Products)
                                                        .FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return (false, "Category not found");
            }
            if(category.Products.Any())
            {
                return (false, "Category cannot be deleted as it has associated products");
            }
            appdbcontext.Categories.Remove(category);
            appdbcontext.SaveChanges();
            return (true, "Category has been deleted");
        }

        public List<Category> GetAllCategories()
        {
            var categories = appdbcontext.Categories.ToList();
            return categories;
        }

        public (bool, string) UpdateCategory(CategoryDTO categoryDTO, int id)
        {
            Category category  = appdbcontext.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
            {
                return (false, "Category not found");
            }
            category.Name = categoryDTO.Name;
            appdbcontext.Categories.Update(category);
            appdbcontext.SaveChanges();
            return (true, "Category has been updated");

        }
    }
}
