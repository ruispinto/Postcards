using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Coloration
    {
        [Key]
        public int ColorId { get; set; }

        [StringLength(15)]
        public string Name { get; set; }

        [StringLength(15)]
        public string NameEn { get; set; }
    }
}
