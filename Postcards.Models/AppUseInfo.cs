using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Postcards.Models
{
    public class AppUseInfo
    {
        [Key]
        public Guid Id { get; set; }

        // User Id
        public string UserId { get; set; }

        // User's name
        public string UserName { get; set; }        // Easy human-readable reference

        public DateTime LoginTimeUTC { get; set; }  // Auditing, security reviews

        public string LoginResult { get; set; }     // Success, Failed, LockedOut

        public string IPAddress { get; set; }       // Security, geo-location

        public string AuthProvider { get; set; }    // Google, Facebook, Local, Microsoft, etc
        public bool IsTwoFactorUsed { get; set; }   // 2FA usage

        public string UserAgent { get; set; }       // Raw user agent string
        public string Browser { get; set; }         // Browser name and version
        public string OperatingSystem { get; set; } // OS name and version
        public string DeviceType { get; set; }      // Desktop, Mobile, Tablet

        [ForeignKey("UserId")]
        [ValidateNever]
        public ApplicationUser ApplicationUser { get; set; }
    }
}
