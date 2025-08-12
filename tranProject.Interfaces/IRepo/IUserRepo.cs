using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.Models.Models;

namespace tranProject.Interfaces.IRepo
{
    public interface IUserRepo
    {
        public void addUser(User user);
    }
}
