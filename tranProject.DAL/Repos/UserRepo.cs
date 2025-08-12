using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.DAL.dbcontext;
using tranProject.Interfaces.IRepo;
using tranProject.Models.Models;

namespace tranProject.DAL.Repos
{
    public class UserRepo(appdbcontext context) : IUserRepo
    {
        public void addUser(User user)
        {
            context.Users.Add(user);
            context.SaveChanges();
        }
    }
}
