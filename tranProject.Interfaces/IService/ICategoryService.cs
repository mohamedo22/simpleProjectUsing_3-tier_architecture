using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;

namespace tranProject.BusinessLL.Services.CatService
{
    public interface ICategoryService
    {
        public void AddCategory(CategoryDTO categoryDTO);
        public (bool, string) UpdateCategory(CategoryDTO categoryDTO,int id);
        public (bool, string) DeleteCategory(int id);
        public List<CategoryDTO> GetAllCategories();
    }
}
