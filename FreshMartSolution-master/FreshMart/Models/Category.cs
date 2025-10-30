using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models
{
    public class Category
    {

        [ForeignKey(nameof(Product))]
        public int ProductId { get; set; }
        ICollection<string> products = new HashSet<string>();
        
    }
}
