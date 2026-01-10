using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Border
    {
        [Key]
        public int BorderId { get; set; }

        [StringLength(20)]
        public string Name { get; set; }

        [StringLength(20)]
        public string NameEn { get; set; }
    }
}
