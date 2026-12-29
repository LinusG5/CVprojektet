using System.Security.Claims;
using CvSite.Data;
using CvSite.Data.Models;
using CvSite.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CvSite.Web.Controllers
{
    public class ProfileController : Controller
    {
        private readonly CvSiteDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _env;
        public ProfileController(CvSiteDbContext context, UserManager<User> userManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

    //get:profile/index/{id}
    [HttpGet]
    public async Task<IActionResult> Index(string? id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var targetUserId = string.IsNullOrEmpty(id) ? currentUserId : id;

            if (string.IsNullOrEmpty(targetUserId)) 
                return RedirectToAction("Login", "Account");

                var user = await _context.Users
                    .Include(u => u.Competences)
                    .Include(u => u.Educations)
                    .Include(u => u.Experiences)
                    .Include(u => u.UserProjects)
                    .ThenInclude(up => up.Project)
                    .FirstOrDefaultAsync(u => u.Id == targetUserId);

                if (user == null)
                    return NotFound();

                //endast inloggade får se privata profiler
                 if (user.IsPrivate && User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            var vm = new ProfileViewModel
            {
                UserId = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email ?? "",
                Address = user.Address,
                ProfileImagePath = string.IsNullOrEmpty(user.ProfileImagePath) ? "/images/default-avatar.png" : user.ProfileImagePath,
                IsPrivate = user.IsPrivate,
                IsOwner = currentUserId == user.Id,
                Competences = user.Competences.ToList(),
                Educations = user.Educations.ToList(),
                Experiences = user.Experiences.ToList(),
                Projects = user.UserProjects.Select(up => up.Project).ToList()
            };

            return View(vm);
        }

        //Get:/profile/edit
        [Authorize]
       [HttpGet]
       public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var vm = new EditProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                IsPrivate = user.IsPrivate,
                ExistingImageUrl = user.ProfileImagePath

            };

            return View(vm);
        }

        //post:/profile/edit
        [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProfileViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var user = await _userManager.GetUserAsync(User);
            if(user == null) return NotFound();

            user.FirstName = vm.FirstName;
            user.LastName = vm.LastName;
            user.Address = vm.Address;
            user.IsPrivate = vm.IsPrivate;

            //Ladda upp profilbild om en fil valts

            if (vm.ProfileImage != null && vm.ProfileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "profiles");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(vm.ProfileImage.FileName)}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ProfileImage.CopyToAsync(stream);
                }

                user.ProfileImagePath = $"/images/profiles/{uniqueFileName}";
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }


    }
}
