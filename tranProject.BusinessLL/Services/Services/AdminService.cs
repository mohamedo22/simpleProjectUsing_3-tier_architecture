using AutoMapper;
using tranProject.Interfaces.IRepo;
using tranProject.Interfaces.IService;
using tranProject.Models.DTOs;

namespace tranProject.BusinessLL.Services.Services
{
    public class AdminService(IMapper mapper, IAdminRepo adminRepo) : IAdminService
    {
        public void AddAdmin(POSTUserDTO admin)
        {
            var adminEntity = mapper.Map<Models.Models.Admin>(admin);
            adminRepo.AddAdmin(adminEntity);
        }
    }
}
