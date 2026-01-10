using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class Serie
    {
        [Key]
        public int SerieId { get; set; }

        [StringLength(4)]
        public string SerieNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string NameOrig { get; set; } = string.Empty;

        [StringLength(250)]
        public string NamePt { get; set; } = string.Empty;

        [StringLength(250)]
        public string NameEn { get; set; } = string.Empty;

        public bool IsScan { get; set; } = false;

        public DateOnly SerieDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        [StringLength(4)]
        public string PrintYear { get; set; } = string.Empty;

        [StringLength(4)]
        public string PhotoYear { get; set; } = string.Empty;

        public bool IsMultiview { get; set; } = false;

        public int TotalPhotos { get; set; } = 1;

        public bool IsIdentical { get; set; } = false;

        [StringLength(100)]
        public string Barcode { get; set; } = string.Empty;

        public bool HasFrame { get; set; } = false;

        public string FrontText { get; set; } = string.Empty;

        public string FrontColor { get; set; } = string.Empty;

        public string BackText { get; set; } = string.Empty;

        public string BackColor { get; set; } = string.Empty;

        [StringLength(150)]
        public string WebPage { get; set; } = string.Empty;

        public bool ShwFrtImg { get; set; } = true;

        [StringLength(100)]
        [ValidateNever]
        public string FrontImg { get; set; } = string.Empty;

        public bool ShwBckImg { get; set; } = false;

        [StringLength(100)]
        [ValidateNever]
        public string BackImg { get; set; } = string.Empty;

        [ValidateNever]
        public string SerieDesc { get; set; } = "-";

        [ValidateNever]
        public string SerieTags { get; set; } = "-";

        [ValidateNever]
        public int SerieCardId { get; set; } = 1;

        [ValidateNever]
        public int OriginCountryId { get; set; } = 250;

        [ValidateNever]
        public int SerieColorId { get; set; } = 1;

        [ValidateNever]
        public int FrontOrientId { get; set; } = 1;

        [ValidateNever]
        public int BackOrientId { get; set; } = 1;

        [ValidateNever]
        public DateTime RegTime { get; set; } = DateTime.UtcNow;




        [ForeignKey("SerieCardId")]
        [ValidateNever]
        public Card Card { get; set; }

        [ForeignKey("OriginCountryId")]
        [ValidateNever]
        public Country Country { get; set; }

        [ForeignKey("SerieColorId")]
        [ValidateNever]
        public Coloration Coloration { get; set; }

        [ForeignKey("FrontOrientId")]
        [ValidateNever]
        public Orientation Orientation1 { get; set; }

        [ForeignKey("BackOrientId")]
        [ValidateNever]
        public Orientation Orientation2 { get; set; }

    }
}
