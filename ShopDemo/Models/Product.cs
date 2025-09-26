using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDemo.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public double Price { get; set; }
        public double ActionPrice { get; set; }
        public string Description { get; set; } = null!;
        public string DescriptionField1 { get; set; } = null!;
        public string DescriptionField2 { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;



        // Category Category
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        // Cart List<Cart>
        public ICollection<Cart> Carts { get; set; } = new List<Cart>();

        // KeyWords List<KeyParams>
        public ICollection<KeyParams> KeyParams { get; set; } = new List<KeyParams>();



    }
}
