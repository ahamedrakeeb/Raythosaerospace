using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.ViewModel
{
    public class ProductAndCartViewModel
    {
        public ProductVM Product { get; set; }
        public ShoppingCartVM ShoppingCartItem { get; set; }
    }
}
