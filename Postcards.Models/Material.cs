using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Material
    {
        [Key]
        [DisplayName("Id")]
        public int MatId { get; set; }

        [StringLength(20)]
        [DisplayName("Material")]
        public string Name { get; set; }

        [StringLength(20)]
        [DisplayName("Material (EN)")]
        public string NameEn { get; set; }
    }
}
