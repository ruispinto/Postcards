using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Shape
    {
        [Key]
        public int ShapeId { get; set; }

        // Name PT
        [StringLength(15)]
        public string Name { get; set; }

        // Name EN
        [StringLength(15)]
        public string NameEn { get; set; }
    }
}
