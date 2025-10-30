using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models.Enum
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }
        public DateOnly Date { get; set; }
        public static double TotalAmount { get; set; }
        public PaymentType payment { get; set; }

        public const double Vat = 0.05;

        [ForeignKey(nameof(Customer))]
        public int CustomerID { get; set; }

        public double CalculateTotalWithVAT(double subtotal)
        {
            return subtotal + (subtotal * Vat);
        }


    }
}
