using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tranProject.BusinessLL.DTOs
{
    public class POSTProductDTO
    {
        public string Name { get; set; }
        public float Price { get; set; }
        public IFormFile Image { get; set; }
        public int CategoryId { get; set; }
        [AllowNull]
        public List<ProductFeedBackDTO>? ProductFeedBacks { get; set; }
    }
}
