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

    }
}
