using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tranProject.DAL.Models
{
    public class ProductFeedBack
    {
        public int ProductFeedBackId { get; set; }
        public string comment { get; set; }
        public string userName { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
