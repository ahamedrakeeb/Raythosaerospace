using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ecommerce.ViewModel
{
    public class ProductVM
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;
 
        public string ProductName { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;
        public int CategoryId { get; set; }

        public decimal ProductPrice { get; set; }

        public string ProductPicUrl { get; set; } = string.Empty;

        public int Quantity { get; set; }


    }

}
