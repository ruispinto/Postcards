using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Size
    {
        [Key]
        public int SizeId { get; set; }

        // Size name PT (e.g., Small, Medium, Large)
        [StringLength(10)]
        public string Name { get; set; }

        // Size name EN (e.g., Small, Medium, Large)
        [StringLength(10)]
        public string NameEn { get; set; }
    }
}
