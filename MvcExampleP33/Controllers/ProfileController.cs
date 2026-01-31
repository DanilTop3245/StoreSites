using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MvcExampleP33.Models;
using MvcExampleP33.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace MvcExampleP33.Controllers
{
    [Authorize]
    public class ProfileController(UserManager<User> userManager, SignInManager<User> signInManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Roles = (await userManager.GetRolesAsync(user)).ToList()
            };
            return View(userDto);
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null) return RedirectToAction("Index");
            return View(new ChangePasswordDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ChangePasswordDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await userManager.GetUserAsync(User);
            if (user is null) return RedirectToAction("Login", "Account");

            // Требуем текущий пароль — безопасность
            if (string.Equals(model.Password, model.NewPassword, System.StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(ChangePasswordDto.NewPassword), "Новый пароль должен отличаться от текущего.");
                return View(model);
            }

            // Стандартная смена пароля с проверкой текущего
            var result = await userManager.ChangePasswordAsync(user, model.Password, model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Обновляем сессию после смены пароля
            await signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "Пароль успешно обновлён.";
            return RedirectToAction("Index");
        }

        // backward compatibility
        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdatePassword(ChangePasswordDto model) => ResetPassword(model);
    }
}
