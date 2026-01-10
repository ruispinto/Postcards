using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class Brand
    {
        [Key]
        public int BrandId { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string NameEn { get; set; }

        [StringLength(500)]
        public string? CompanyGroup { get; set; }

        [StringLength(20)]
        public string? BrandAbr { get; set; }

        [StringLength(150)]
        public string? WebPage { get; set; }





        [DisplayName("País")]
        [ValidateNever]
        public int? BrandCountryId { get; set; }

        [ForeignKey("BrandCountryId")]
        [ValidateNever]
        public Country Country { get; set; }

        [DisplayName("Logo")]
        [ValidateNever]
        public string? BrandImage { get; set; }
    }
}
