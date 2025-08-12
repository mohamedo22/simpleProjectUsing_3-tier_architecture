using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.BusinessLL.DTOs;
using tranProject.DAL.Models;

namespace tranProject.BusinessLL.IRepo
{
    public interface ICategoryRepo
    {
        public void AddCategory(Category category);
        public (bool, string) UpdateCategory(CategoryDTO categoryDTO, int id);
        public (bool, string) DeleteCategory(int id);
        public List<Category> GetAllCategories();
    }
}
