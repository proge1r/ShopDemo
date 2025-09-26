using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDemo.Models
{
    public class KeyParams
    {
        public Guid Id { get; set; }








        //Product Product
        public Guid ProductId { get; set; } //FK
        public Product Product { get; set; } = null!;


        // KeyWords Word
        public Guid KeyWordId { get; set; } //FK
        public Word KeyWord { get; set; } = null!;

    }
}
