using System.ComponentModel.DataAnnotations;
using CvSite.Data.Models; 
namespace CvSite.Web.Models
{
    public class ManageCvViewModel
    {
        //Befintliga poster som listas på sidan
        public List<Competence> Competences { get; set; } = new();
        public List<Education> Educations { get; set; } = new();
        public List<Experience> Experiences { get; set; } =new();

        //Formulärfält för ny kompetens
        [Display(Name = "Ny kompetens (t.ex. C#, SQL)")]
        public string? NewCompetenceName { get; set; }

        //Formulärfält för ny utbildning
        [Display(Name = "Skola/lärosäte")]
        public string? NewSchool {  get; set; }

        [Display(Name = "Program/utblidning")]
        public string? NewProgram {  get; set; }

        [Display(Name = "Startår")]
        public int? NewEduStartYear { get; set; }

        [Display(Name = "Slutår (lämna tomt om pågående)")]
        public int? NewEduEndYear { get; set; }

        //Formulärfält för ny erfarenhet
        [Display(Name = "Roll/titel")]
        public string? NewRole { get; set; }

        [Display(Name = "Företag/arbetsplats")]
        public string? NewCompany { get; set; }

        [Display(Name = "Startdatum")]
        public DateTime? NewExpStartDate { get; set; }

        [Display(Name = "Slutdatum (lämna tomt om pågående)")]
        public DateTime? NewExpEndDate { get; set; }
    }
}
