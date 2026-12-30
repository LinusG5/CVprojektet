using System.ComponentModel.DataAnnotations;

namespace CvSite.Web.Models
{
    public class ProjectFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ange en titel.")]
        [StringLength(150, ErrorMessage = "Titeln får max vara 150 tecken.")]
        [Display(Name = "Titel")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Ange en beskrivning")]
        [StringLength(1500, ErrorMessage = "Beskrivningen får max vara 1500 tecken.")]
        [Display(Name = "Beskrivning")]
        public string Description { get; set; } = "";
    }
}
