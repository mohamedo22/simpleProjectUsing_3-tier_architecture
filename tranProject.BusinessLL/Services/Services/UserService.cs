using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.Interfaces.IRepo;
using tranProject.Interfaces.IService;
using tranProject.Models.DTOs;
using tranProject.Models.Models;

namespace tranProject.BusinessLL.Services.Services
{
    public class UserService(IMapper mapper,IUserRepo userRepo) : IUserService
    {
        public void addUser(POSTUserDTO UserDTO)
        {
            var user = mapper.Map<User>(UserDTO);
            userRepo.addUser(user);
        }
    }
}
