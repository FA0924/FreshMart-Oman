using FreshMart.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models
{
    public class SaleDetail

    {

        public int SaleDetaiID { get; set; }

        public int QuantitySold { get; set; }

        public static double Subtotal { get; set; }
        [ForeignKey(nameof(Sale))]
        public int OrderId { get; set; }
        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        public double CalculateSubtotal(Product product)
        {
            return QuantitySold * product.UnityPrice;
        }
    }
}
