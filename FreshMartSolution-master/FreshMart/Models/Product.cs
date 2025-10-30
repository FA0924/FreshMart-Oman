using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public string Name { get; set; }
        
        public int UnityPrice { get; set; }

        public int QuantityinStock { get; set; }

        public bool isLowStock => QuantityinStock < 10 && QuantityinStock >= 0;

        [ForeignKey(nameof(Suplier))]
        public int suplierid { get; set; }

        public string LowStock()
        {
            if (QuantityinStock < 10 && QuantityinStock > 0)
            {
                isLowStock = true;
                return "Low Stock";
            }
            else if(QuantityinStock < 0)
            {
                return "Your input wrong";

            }
            else
            {
                isLowStock = false;
                return "The item that You Want Is Available";
            }

        }

        public Product(int productId, string name, int unityPrice, int quantityinStock, bool isLowStock)
        {
            ProductId = productId;
            Name = name;
            UnityPrice = unityPrice;
            QuantityinStock = quantityinStock;
            this.isLowStock = isLowStock;
            

        }


    }
}
