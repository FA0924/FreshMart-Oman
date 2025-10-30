using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreshMart.Models
{
    public class Suplier
    {
        [Key]
        public int suplierid { get; set; }
        public string Name { get; set; }

        public string ContactPerson { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public string Street { get; set; }
    }
}
