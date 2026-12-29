using System.ComponentModel.DataAnnotations;
namespace CvSite.Web.Models

{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ange ett förnamn.")]
        [StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Ange ett efternamn.")]
        [StringLength(50)]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Ange en E-postadress.")]
        [EmailAddress(ErrorMessage = "Ogiltig E-postadress.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Ange ett lösenord.")]
        [StringLength(100, ErrorMessage = "Lösenordet {0} måste vara {2} eller max {1} tecken långt.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Lösenordet matchar inte.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
