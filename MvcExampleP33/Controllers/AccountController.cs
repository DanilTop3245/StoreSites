using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MvcExampleP33.Models;
using MvcExampleP33.Models.Forms;
using System.Security.Claims;

namespace MvcExampleP33.Controllers;

public class AccountController(UserManager<User> userManager, SignInManager<User> signInManager) : Controller
{
    // /Account/Login
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginForm());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        // Попытка найти по имени пользователя, затем по email
        var user = await userManager.FindByNameAsync(form.Login)
                   ?? await userManager.FindByEmailAsync(form.Login);

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return View(form);
        }

        // Проверка пароля и вход
        var signInResult = await signInManager.CheckPasswordSignInAsync(user, form.Password, lockoutOnFailure: false);
        if (!signInResult.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return View(form);
        }

        await signInManager.SignInAsync(user, isPersistent: form.RememberMe);
        return RedirectToAction("Index", "Home");
    }

    // /Account/Register
    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterForm());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        if (form.Password != form.ConfirmPassword)
        {
            ModelState.AddModelError(nameof(RegisterForm.ConfirmPassword), "Пароли не совпадают");
            return View(form);
        }

        // Create new user
        var user = new User
        {
            UserName = form.Login,
            Email = form.Login,
        };
        var result = await userManager.CreateAsync(user, form.Password);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Errors.First().Description);
            return View(form);
        }

        await userManager.AddToRoleAsync(user, RoleConstants.User);

        // Sign in new user via SignInManager (ensures cookies/tokens created correctly)
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> AccessDenied()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
