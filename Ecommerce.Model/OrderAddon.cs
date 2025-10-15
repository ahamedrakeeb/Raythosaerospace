using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Model
{
    public class OrderAddon
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; } // Foreign key to Order

        public int OrderLineItemId { get; set; } // Foreign key to Order
        public string ServiceName { get; set; }
        public string Addon { get; set; }
        public decimal Price { get; set; }

        // Navigation property to access the associated Order
        public OrderM Order { get; set; }

        // Navigation property to access the associated Order
        public OrderLineItemM OrderLineItem { get; set; }
    }
}
