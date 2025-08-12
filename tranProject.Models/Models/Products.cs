using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tranProject.DAL.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public float Price { get; set; }
        public string imageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        [AllowNull]
        public List<ProductFeedBack>? ProductFeedBacks { get; set; } = new List<ProductFeedBack>();
    }
}
