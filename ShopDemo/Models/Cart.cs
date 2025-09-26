using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDemo.Models
{
    public class Cart
    {
        public Guid Id { get; set; }





        // Product Product 
        public Guid ProductId { get; set; }
        public Product Product { get; set; } = null!;

        // User User
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
