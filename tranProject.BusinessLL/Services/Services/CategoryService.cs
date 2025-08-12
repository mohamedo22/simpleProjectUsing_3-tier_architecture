using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.BusinessLL.IRepo;
using tranProject.BusinessLL.Services;
using tranProject.DAL.Models;
namespace tranProject.BusinessLL.Services.CatService
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo categoryRepo;
        private readonly IMapper mapper;

        public CategoryService(ICategoryRepo categoryRepo, IMapper mapper)
        {
            this.categoryRepo = categoryRepo;
            this.mapper = mapper;
        }

        public void AddCategory(CategoryDTO categoryDTO)
        {
            if (categoryDTO == null)
            {
                return;
            }

            var newCategory = mapper.Map<Category>(categoryDTO);
            categoryRepo.AddCategory(newCategory);
        }

        public (bool,string) DeleteCategory(int id)
        {
           var result = categoryRepo.DeleteCategory(id);
            if (result.Item1)
            {
                return (true, "Category has been deleted");
            }
            return (false, result.Item2);
        }

        public List<CategoryDTO> GetAllCategories()
        {
            var categoreys = categoryRepo.GetAllCategories();
            var categoryDto = mapper.Map<List<CategoryDTO>>(categoreys);
            return categoryDto;
        }

        public (bool, string) UpdateCategory(CategoryDTO categoryDTO,int id)
        {
            if (categoryDTO == null)
            {
                return (false, "Category data is null");
            }
            var result = categoryRepo.UpdateCategory(categoryDTO, id);
            if (result.Item1)
            {
                return (true, "Category has been updated");
            }
            return (false, result.Item2);
        }
    }
}
