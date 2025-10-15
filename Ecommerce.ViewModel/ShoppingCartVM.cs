using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.ViewModel
{
    public class ShoppingCartVM
    {
        public Guid ID { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public List<AddOnVM> addOns { get; set; } = new List<AddOnVM>();
        public decimal addonsTotal { get; set; }


        // Constructor to generate a unique identifier for ID property
        public ShoppingCartVM()
        {
            ID = Guid.NewGuid();
        }

    }
}
