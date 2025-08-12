using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tranProject.Models.JWTConfig
{
    public class JWTConfigration
    {
            public string Issuer { get; set; }
            public string Audience { get; set; }
            public string Key { get; set; }

    }
}
