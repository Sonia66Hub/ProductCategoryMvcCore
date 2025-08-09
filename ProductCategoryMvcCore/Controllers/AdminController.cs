using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCategoryMvcCore.Services;
using ProductCategoryMvcCore.ViewModels;

namespace ProductCategoryMvcCore.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class AdminController : Controller
    {
        private readonly IUserService _userService;

        public AdminController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsers();
            var userRoles = users.Select(user => new UserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.Email, // Using email as username for display
                Email = user.Email,
                Roles = user.Roles
            }).ToList();

            return View(userRoles);
        }

        [HttpGet]
        public async Task<IActionResult> ManageUserRoles(string userId)
        {
            var user = await _userService.GetUserById(userId);
            if (user == null)
            {
                return NotFound();
            }

            // In a real app, roles would come from a defined list/database
            // For this example, we'll assume "Admin" and "User" are the only possible roles.
            var allPossibleRoles = new List<string> { "Admin", "User" };

            var model = new ManageUserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.Email, // Using email as username for display
                UserEmail = user.Email,
                Roles = allPossibleRoles.Select(roleName => new RoleSelection
                {
                    // RoleId is not used in this non-Identity setup, but keeping for ViewModel consistency
                    RoleId = roleName, // Using roleName as Id for simplicity
                    RoleName = roleName,
                    IsSelected = user.Roles.Contains(roleName)
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageUserRoles(ManageUserRolesViewModel model)
        {
            var user = await _userService.GetUserById(model.UserId);
            if (user == null)
            {
                return NotFound();
            }

            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName).ToList();

            await _userService.UpdateUserRoles(user.Id, selectedRoles);

            return RedirectToAction(nameof(Index));
        }
    }
}
