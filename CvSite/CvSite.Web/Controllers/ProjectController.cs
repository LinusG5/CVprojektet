using CvSite.Data;
using CvSite.Data.Models;
using CvSite.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace CvSite.Web.Controllers
{
    public class ProjectController : Controller
    {
        private readonly CvSiteDbContext _context;
        private readonly UserManager<User> _userManager;

        public ProjectController(CvSiteDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var projects = await ProjectsWithMembers()
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var model = projects.Select(ToViewModel).ToList();
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var project = await ProjectsWithMembers()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            return View(ToViewModel(project));
        }

        private IQueryable<Project> ProjectsWithMembers()
        {
            return _context.Projects
                .Include(p => p.UserProjects)
                .ThenInclude(up => up.User);
        }

        private ProjectViewModel ToViewModel(Project project)
        {
            bool isLoggedIn = User.Identity?.IsAuthenticated == true;
            string? currentUserId = _userManager.GetUserId(User);

            return new ProjectViewModel
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                CreatedAt = project.CreatedAt,
                CanEdit = currentUserId != null && project.CreatedByUserId == currentUserId,
                IsMember = currentUserId != null && project.UserProjects.Any(up => up.UserId == currentUserId),
                Members = project.UserProjects
                    .Where(up => up.User.IsActive && (isLoggedIn || !up.User.IsPrivate))
                    .Select(up => new ProjectMemberViewModel
                    {
                        UserId = up.UserId,
                        FullName = up.User.FirstName + " " + up.User.LastName
                    })
                    .ToList()
            };
        }
    }
}
