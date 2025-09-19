using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Border
    {
        [Key]
        [DisplayName("Id")]
        public int BorderId { get; set; }

        [StringLength(20)]
        [DisplayName("Border type")]
        public string Name { get; set; }

        [StringLength(20)]
        [DisplayName("Border type (EN)")]
        public string NameEn { get; set; }
    }
}
