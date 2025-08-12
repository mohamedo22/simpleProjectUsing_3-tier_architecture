using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.Models.DTOs;

namespace tranProject.Interfaces.IService
{
    public interface IUserService
    {
        public void addUser(POSTUserDTO UserDTO);
    }
}
