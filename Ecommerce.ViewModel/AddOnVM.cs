using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.ViewModel
{
    public class AddOnVM
    {

        public string Name { get; set; } = "Unknown";
        public string SubText { get; set; } = String.Empty;
        public decimal Price { get; set; } = decimal.Zero;
        public int Quentity { get; set; } = 0;

        public string Code { get; set; }

        public string ItemID { get; set; }
    }
}
