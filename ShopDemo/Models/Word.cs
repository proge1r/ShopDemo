using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopDemo.Models
{
    public class Word
    {
        public Guid Id { get; set; }
        public string Header { get; set; } = null!;
        public string KeyWord { get; set; } = null!;


        // List<KeyParams>
        public ICollection<KeyParams> KeyParams { get; set; } = new List<KeyParams>();


    }
}
