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
    public class AdminRepo(appdbcontext context) : IAdminRepo
    {
        public void AddAdmin(Admin admin)
        {
            context.Admins.Add(admin);
            context.SaveChanges();
        }
    }
}
