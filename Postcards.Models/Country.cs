using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Postcards.Models
{
    public class Country
    {
        [Key]
        public int CountryId { get; set; }

        [StringLength(150)]
        public string NamePt { get; set; }

        [StringLength(150)]
        public string NameEn { get; set; }

        [StringLength(2)]
        public string IsoRegion { get; set; }

        [StringLength(3)]
        public string IsoLang { get; set; }

        public string CountryDesc { get; set; }
    }
}
