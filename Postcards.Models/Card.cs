using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class Card
    {
        [Key]
        public int CardId { get; set; }

        // Postcard Number
        [StringLength(50)]
        public string CardNumber { get; set; } = string.Empty;

        // Original Title
        [StringLength(250)]
        public string NameOrig { get; set; } = string.Empty;

        // Title in Portuguese
        [StringLength(250)]
        public string NamePt { get; set; } = string.Empty;

        // Is active ?
        public bool IsActive { get; set; } = true;

        // Is visible ?
        public bool IsVisible { get; set; } = true;

        // Is favorite ?
        public bool IsFav { get; set; } = false;

        // Has been scanned ?
        public bool IsScan { get; set; } = true;

        // Year of Print
        [StringLength(4)]
        public string PrintYear { get; set; } = string.Empty;

        // Year of the Image
        [StringLength(4)]
        public string PhotoYear { get; set; } = string.Empty;

        // Multi-view postcard ?
        public bool IsMultiview { get; set; } = false;

        // Number of photos (if multiview)
        public int TotalPhotos { get; set; } = 1;

        // Is a set ?
        public bool IsSeries { get; set; } = false;

        // Is a puzzle ?
        public bool IsPuzzle { get; set; } = false;

        // Are there identical postcards ?
        public bool IsIdentical { get; set; } = false;

        // Barcode
        [StringLength(100)]
        public string Barcode { get; set; } = string.Empty;

        // Has frame ?
        public bool HasFrame { get; set; } = false;

        // Size in mm
        [StringLength(15)]
        public string Dimensions { get; set; } = string.Empty;

        // Front Text
        public string FrontText { get; set; } = string.Empty;

        // Front Text Color
        public string FrontColor { get; set; } = string.Empty;

        // Back Text
        public string BackText { get; set; } = string.Empty;

        // Back Text Color
        public string BackColor { get; set; } = string.Empty;

        // Web Page
        [StringLength(150)]
        public string WebPage { get; set; } = string.Empty;

        // Show Front Image ?
        public bool ShwFrtImg { get; set; } = true;

        // Front Image
        [StringLength(100)]
        [ValidateNever]
        public string FrontImg { get; set; } = string.Empty;

        // Show Back Image ?
        public bool ShwBckImg { get; set; } = false;

        // Back Image
        [StringLength(100)]
        [ValidateNever]
        public string BackImg { get; set; } = string.Empty;

        // Comments
        [ValidateNever]
        public string CardDesc { get; set; } = "-";

        // Tags
        public string CardTags { get; set; } = "-";




        // Country (photo)
        [ValidateNever]
        public int OriginCountryId { get; set; }

        [ForeignKey("OriginCountryId")]
        [ValidateNever]
        public Country Country1 { get; set; }


        // Country (print)
        [ValidateNever]
        public int PrintedCountryId { get; set; }

        [ForeignKey("PrintedCountryId")]
        [ValidateNever]
        public Country Country2 { get; set; }


        // Publisher
        [ValidateNever]
        public int CardBrandId { get; set; }

        [ForeignKey("CardBrandId")]
        [ValidateNever]
        public Brand Brand { get; set; }


        // Coloration
        [ValidateNever]
        public int CardColorId { get; set; }

        [ForeignKey("CardColorId")]
        [ValidateNever]
        public Coloration Coloration { get; set; }


        // Size
        [ValidateNever]
        public int CardSizeId { get; set; }

        [ForeignKey("CardSizeId")]
        [ValidateNever]
        public Size Size { get; set; }


        // Shape
        [ValidateNever]
        public int CardShapeId { get; set; }

        [ForeignKey("CardShapeId")]
        [ValidateNever]
        public Shape Shape { get; set; }


        // Material
        [ValidateNever]
        public int CardMatId { get; set; }

        [ForeignKey("CardMatId")]
        [ValidateNever]
        public Material Material { get; set; }


        // Border
        [ValidateNever]
        public int CardBorderId { get; set; }

        [ForeignKey("CardBorderId")]
        [ValidateNever]
        public Border Border { get; set; }


        // Orientation (front)
        [ValidateNever]
        public int FrontOrientId { get; set; }

        [ForeignKey("FrontOrientId")]
        [ValidateNever]
        public Orientation Orientation1 { get; set; }


        // Orientation (back)
        [ValidateNever]
        public int BackOrientId { get; set; }

        [ForeignKey("BackOrientId")]
        [ValidateNever]
        public Orientation Orientation2 { get; set; }



        // Puzzle Image (front)
        [StringLength(100)]
        [ValidateNever]
        public string PuzzleFrtImg { get; set; }

        // Postcard Number
        [StringLength(10)]
        [ValidateNever]
        public string Number { get; set; }

        // Need replacement ?
        [ValidateNever]
        public bool NeedReplace { get; set; }

        [ValidateNever]
        public DateTime RegTime { get; set; } = DateTime.UtcNow;




        // Title in English
        [StringLength(250)]
        public string NameEn { get; set; }

    }
}
