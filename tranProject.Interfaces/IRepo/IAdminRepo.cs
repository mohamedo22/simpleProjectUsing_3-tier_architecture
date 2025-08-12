using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.Models.Models;

namespace tranProject.Interfaces.IRepo
{
    public interface IAdminRepo
    {
        public void AddAdmin(Admin admin);
    }
}
