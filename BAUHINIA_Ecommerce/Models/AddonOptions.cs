using System;
using System.Collections.Generic;

namespace BAUHINIA_Ecommerce.Models
{
    public class Addon
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Price { get; set; }
    }

    public class AddonOptions
    {
        public static List<Addon> GetPaintOptions()
        {
            return new List<Addon>
        {
            
            new Addon { Name = "Red", Code = "red", Price = 500 },
            new Addon { Name = "Blue", Code = "blue", Price = 500 },
            new Addon { Name = "Light Green", Code = "light_green", Price = 750 },
            new Addon { Name = "Grey", Code = "grey", Price = 1000 }
        };
        }

        public static List<Addon> GetSeatBrandOptions()
        {
            return new List<Addon>
        {
 
            new Addon { Name = "Stelia", Code = "type1", Price = 2500 },
            new Addon { Name = "Recaro", Code = "type2", Price = 2500 },
            new Addon { Name = "Collins Aerospace", Code = "type3", Price = 3000 },
            new Addon { Name = "Haeco", Code = "type4", Price = 7000 }
        };
        }

        public static List<Addon> GetSeatConfigOptions()
        {
            return new List<Addon>
        {
           
            new Addon { Name = "First Class", Code = "type1", Price = 1500 },
            new Addon { Name = "Business Class", Code = "type2", Price = 2500 },
            new Addon { Name = "Premium Economy", Code = "type3", Price = 4000 }
        };
        }

        public static List<Addon> GetInteriorDesignOptions()
        {
            return new List<Addon>
        {
 
            new Addon { Name = "Master Bedroom Suite", Code = "type1", Price = 1500 },
            new Addon { Name = "Full Bar and Kitchen", Code = "type2", Price = 2500 },
            new Addon { Name = "King Living Space", Code = "type3", Price = 4000 }
        };
        }
    }
}
