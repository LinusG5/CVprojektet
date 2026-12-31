using System.Security.Claims;
using System.Xml.Linq;
using CvSite.Data;
using CvSite.Data.Models;
using CvSite.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace CvSite.Web.Controllers
{
    [Authorize]
    public class CvController : Controller
    {
        private readonly CvSiteDbContext _context;

        public CvController(CvSiteDbContext context)
        {
            _context = context;
        }

        //Hämtar ID:t på den som är inlogad just nu
        private string GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        //Get: /Cv/manage - hämtar allt innehål och visar hanteringssidan
        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            var userId = GetCurrentUserId();

            var vm = new ManageCvViewModel
            {
                Competences = await _context.Competences.Where(c => c.UserId == userId).ToListAsync(),
                Educations = await _context.Educations.Where(e => e.UserId == userId).ToListAsync(),
                Experiences = await _context.Experiences.Where(e => e.UserId == userId).ToListAsync()
            };

            return View(vm);
        }

        //Kompetenser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCompetence(string newCompetenceName)
        {
            if (!string.IsNullOrWhiteSpace(newCompetenceName))
            {
                _context.Competences.Add(new Competence
                    {
                    Name = newCompetenceName.Trim(),
                        UserId = GetCurrentUserId(),
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompetence(int id, string name)
        {
            var item = await _context.Competences.FirstOrDefaultAsync(c => c.Id == id && c.UserId == GetCurrentUserId());

            if (item!=null && !string.IsNullOrWhiteSpace(name))
            {
                item.Name = name.Trim();
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCompetence(int id)
        {
            var item = await _context.Competences.FirstOrDefaultAsync(c => c.Id == id && c.UserId == GetCurrentUserId());

            if (item!= null)
            {
                _context.Competences.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        //Utbildningar
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEducation (string newSchool, string newProgram, int newEduStartYear, int? newEduEndYear)
        {
            if (!string.IsNullOrWhiteSpace(newSchool) && !string.IsNullOrWhiteSpace(newProgram))
            {
                _context.Educations.Add(new Education
                {
                    School = newSchool.Trim(),
                    Program = newProgram.Trim(),
                    StartYear = newEduStartYear,
                    EndYear = newEduEndYear,
                    UserId = GetCurrentUserId()
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditEducation(int id, string school, string program, int startYear, int? endYear)
        {
            var item = await _context.Educations.FirstOrDefaultAsync(e => e.Id == id && e.UserId == GetCurrentUserId());

            if (item != null && !string.IsNullOrWhiteSpace(school) && !string.IsNullOrWhiteSpace(program))
            {
                item.School = school.Trim();
                item.Program = program.Trim();
                item.StartYear = startYear;
                item.EndYear = endYear;
                await _context.SaveChangesAsync();

            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteEducation(int id)
        {
            var item = await _context.Educations.FirstOrDefaultAsync(e => e.Id == id && e.UserId == GetCurrentUserId());

            if (item != null)
            {
                _context.Educations.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        //Erfarenheter

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddExperience(string newRole, string newCompany, string? newDescription, DateTime newExpStartDate, DateTime? newExpEndDate)
        {
            if (!string.IsNullOrWhiteSpace(newRole) && !string.IsNullOrWhiteSpace(newCompany))
            {
                _context.Experiences.Add(new Experience
                {
                    Role = newRole.Trim(),
                    Company = newCompany.Trim(),
                    Description = string.IsNullOrWhiteSpace(newDescription) ? null : newDescription.Trim(),
                    StartDate = newExpStartDate,
                    EndDate = newExpEndDate,
                    UserId = GetCurrentUserId()
                });
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> EditExperience(int id, string role, string company, string? description, DateTime startDate, DateTime? endDate)
        {
            var item = await _context.Experiences.FirstOrDefaultAsync(e => e.Id == id && e.UserId == GetCurrentUserId());

            if (item != null && !string.IsNullOrWhiteSpace(role) && !string.IsNullOrWhiteSpace(company))
            {
                item.Role = role.Trim();
                item.Company = company.Trim();
                item.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
                item.StartDate = startDate;
                item.EndDate = endDate;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteExperience(int id)
        {
            var item = await _context.Experiences.FirstOrDefaultAsync(e => e.Id == id && e.UserId == GetCurrentUserId());

            if (item != null)
            {
                _context.Experiences.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Manage));
        }

        //XML-Export
        [HttpGet]
        [AllowAnonymous] //Gör att även utloggade kan ladda ner XML på offentligt CV

        public async Task<IActionResult> ExportXml (string? id)
        {
            var targetUserId = string.IsNullOrEmpty(id) ? GetCurrentUserId() : id;
            if (string.IsNullOrEmpty(targetUserId)) return NotFound();

            var user = await _context.Users
                .Include(u => u.Competences)
                .Include(u => u.Educations)
                .Include(u => u.Experiences)
                .Include(u => u.UserProjects)
                .ThenInclude(up => up.Project)
                .FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (user == null) return NotFound();

            //Spärra Xml-nedladdning för utloggade om profilen är privat
            if (user.IsPrivate && User.Identity?.IsAuthenticated != true)
                return RedirectToAction("Login", "Account");

            var doc = new XDocument(
    new XDeclaration("1.0", "utf-8", "yes"),
    new XElement("CV",
        new XElement("Person",
            new XElement("FirstName", user.FirstName),
            new XElement("LastName", user.LastName),
            new XElement("Email", user.Email ?? ""),
            new XElement("Address", user.Address ?? "")
        ),
        new XElement("Competences",
            user.Competences.Select(c => new XElement("Competence", c.Name))
        ),
        new XElement("Educations",
            user.Educations.Select(e => new XElement("Education",
                new XElement("Program", e.Program),
                new XElement("School", e.School),
                new XElement("StartYear", e.StartYear),
                new XElement("EndYear", e.EndYear?.ToString() ?? "Pågående")
            ))
        ),
        new XElement("Experiences",
            user.Experiences.Select(ex => new XElement("Experience",
                new XElement("Role", ex.Role),
                new XElement("Company", ex.Company),
                new XElement("Description", ex.Description ?? ""),
                new XElement("StartDate", ex.StartDate.ToString("yyyy-MM-dd")),
                new XElement("EndDate", ex.EndDate?.ToString("yyyy-MM-dd") ?? "Pågående")
            ))
        ),
        new XElement("Projects",
            user.UserProjects.Select(up => new XElement("Project",
                new XElement("Title", up.Project.Title),
                new XElement("Description", up.Project.Description)
            ))
        )
    )
);


            var xmlBytes = System.Text.Encoding.UTF8.GetBytes(doc.ToString());
            return File(xmlBytes, "application/xml", $"CV_{user.FirstName}_{user.LastName}.xml");

        }

    }
}
