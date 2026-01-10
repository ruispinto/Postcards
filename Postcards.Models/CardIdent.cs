using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class CardIdent
    {
        [Key]
        public int IdentId { get; set; }

        public string? DescFrtIdent { get; set; }

        public string? DescBckIdent { get; set; }





        [ValidateNever]
        public int? CardOrigId { get; set; }

        [ForeignKey("CardOrigId")]
        [ValidateNever]
        public Card Card1 { get; set; }


        [ValidateNever]
        public int? CardIdentId { get; set; }

        [ForeignKey("CardIdentId")]
        [ValidateNever]
        public Card Card2 { get; set; }




        public string? DescFrtIdentEn { get; set; }

        public string? DescBckIdentEn { get; set; }
    }
}
