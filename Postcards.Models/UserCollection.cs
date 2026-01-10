using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class UserCollection
    {
        [Key]
        public int ColId { get; set; }

        // User Id
        [StringLength(450)]
        public string UserCollectorId { get; set; } = "1";

        // Postcard Id
        [ValidateNever]
        public int UserCardId { get; set; } = 1;

        // 1-i have / 2-i want / 3-not interested / 4-repeated // 5-missing / 6-who has it
        public int UserChoosing { get; set; } = 1;

        // Quantity owned
        public int QtyOwned { get; set; } = 1;

        // Is favorite?
        public bool IsFav { get; set; } = false;

        // Date of transaction
        public DateOnly TransactDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        // Type of transaction
        public int TransactType { get; set; } = 4;  // 1 - Compra, 2 - Troca, 3 - Oferta, 4 - Outro

        // Cost / Value of transaction
        public double TransactValue { get; set; } = 0.0;

        // Place of transaction (purchase / offer / trade)
        [StringLength(50)]
        public string TransactPlace { get; set; } = string.Empty;

        // Country Id
        [ValidateNever]
        public int UserCountryId { get; set; } = 250;

        // Comments
        public string Description { get; set; } = string.Empty;





        [ForeignKey("UserCollectorId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }

        [ForeignKey("UserCardId")]
        [ValidateNever]
        public Card Card { get; set; }

        [ForeignKey("UserCountryId")]
        [ValidateNever]
        public Country Country { get; set; }
    }
}
