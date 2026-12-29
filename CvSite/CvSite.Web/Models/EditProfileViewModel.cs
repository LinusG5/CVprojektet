using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
namespace CvSite.Web.Models
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "Förnamn är obligatoriskt")]
        [Display(Name = "Förnamn")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Efternamn är obligatoriskt")]
        [Display(Name = "Efternamn")]

        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Address")]
        public string? Address {  get; set; }

        [Display(Name = "Privat profil (endast inloggade kan se ditt CV)")]
        public bool IsPrivate { get; set; }

        [Display (Name = "Ladda upp ny profilbild")]
        public IFormFile? ProfileImage { get; set; }

        public string? ExistingImageUrl { get; set; }


    }
}
