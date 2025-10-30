using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models.Enum
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        [Required]
        public string Email { get; set; }

        public int  Points { get; set; }

        public MemberShiplevel member {  get; set; }
        public PaymentType paymentType { get; set; }

        public string goldMember()
        {
            //MemberShiplevel.Gold
            double x = 0.10;
            double totalPurchase= Sale.TotalAmount* x;
            return$"You are Gold member You Have dicount 10%{totalPurchase}";
        }


    }
}
