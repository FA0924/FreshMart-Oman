using FreshMart.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models
{
    public class PhoneNumber
    {
        public string phoneNumber { get; set; }
        [ForeignKey(nameof(Suplier))]
        public int suplierid { get; set; }
        [ForeignKey(nameof(Customer))]
        public int CustomerID { get; set; }
    }
}
