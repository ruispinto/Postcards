using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Size
    {
        [Key]
        [DisplayName("Id")]
        public int SizeId { get; set; }

        [StringLength(10)]
        [DisplayName("Size")]
        public string Name { get; set; }

        [StringLength(10)]
        [DisplayName("Size (EN)")]
        public string NameEn { get; set; }
    }
}
