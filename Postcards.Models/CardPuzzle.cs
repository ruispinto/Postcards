using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class CardPuzzle
    {
        [Key]
        public int PuzzleId { get; set; }

        public int PuzzleCardId { get; set; } = 0;

        public int PuzzleNumber { get; set; } = 0;

        public bool ShwFrtImg { get; set; } = false;

        [StringLength(120)]
        [ValidateNever]
        public string FrontImg { get; set; } = string.Empty;

        public bool ShwBckImg { get; set; } = false;

        [StringLength(120)]
        [ValidateNever]
        public string BackImg { get; set; } = string.Empty;

        [ValidateNever]
        public string PuzzleDesc { get; set; } = "-";





        [ForeignKey("PuzzleCardId")]
        [ValidateNever]
        public Card Card { get; set; }

        [StringLength(250)]
        public string NameOrig { get; set; } = string.Empty;

        [StringLength(250)]
        public string NamePt { get; set; } = string.Empty;

        [StringLength(250)]
        public string NameEn { get; set; } = string.Empty;
    }
}
