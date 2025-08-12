using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tranProject.Models.DTOs;

namespace tranProject.BusinessLL.JWT
{
    public interface IToken
    {
        public string GenerateToken(POSTUserDTO userDTO,char role);
    }
}
