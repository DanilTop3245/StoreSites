using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcExampleP33.Models;
using System.Security.Claims;
using System.Linq;
using System.Collections.Generic;
using MvcExampleP33.Models.Dto;

namespace MvcExampleP33.Controllers;

[Authorize(Roles = RoleConstants.Admin)]
public class UserController(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users.ToListAsync();
        var model = new List<UserDto>();
        foreach (var u in users)
        {
            var roles = await userManager.GetRolesAsync(u);
            model.Add(new UserDto { Id = u.Id, Email = u.Email, Roles = roles.ToList() });

        }
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Roles(int id)
    {
        var user = await userManager.FindByIdAsync(id.ToString());
        if (user is null) return NotFound();

        var currentClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(currentClaim, out var currentUserId) && currentUserId == id)
        {
            TempData["Error"] = "Нельзя менять роли самому себе.";
            return RedirectToAction(nameof(Index));
        }

        var allRoles = await roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var userRoles = await userManager.GetRolesAsync(user);

        var model = new UserRolesViewModel
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Roles = allRoles.Select(r => new RoleItem { Name = r, Selected = userRoles.Contains(r) }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Roles(UserRolesViewModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString());
        if (user is null) return NotFound();

        var currentClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(currentClaim, out var currentUserId) && currentUserId == model.UserId)
        {
            TempData["Error"] = "Нельзя менять роли самому себе.";
            return RedirectToAction(nameof(Index));
        }

        var selected = model.Roles.Where(r => r.Selected).Select(r => r.Name).ToList();
        var currentRoles = await userManager.GetRolesAsync(user);

        var toAdd = selected.Except(currentRoles).ToList();
        var toRemove = currentRoles.Except(selected).ToList();

        if (toAdd.Any())
        {
            var addResult = await userManager.AddToRolesAsync(user, toAdd);
            if (!addResult.Succeeded)
            {
                TempData["Error"] = "Ошибка при добавлении ролей.";
                return RedirectToAction(nameof(Index));
            }
        }

        if (toRemove.Any())
        {
            var removeResult = await userManager.RemoveFromRolesAsync(user, toRemove);
            if (!removeResult.Succeeded)
            {
                TempData["Error"] = "Ошибка при удалении ролей.";
                return RedirectToAction(nameof(Index));
            }
        }

        TempData["Success"] = "Роли обновлены.";
        return RedirectToAction(nameof(Index));
    }
}
