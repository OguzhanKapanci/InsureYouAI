using InsureYouAI.Dtos;
using InsureYouAI.Entities;
using InsureYouAI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InsureYouAI.Controllers;

public class LoginController : Controller
{
    private readonly SignInManager<AppUser> _signInManager;

    public LoginController(SignInManager<AppUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Index(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginDto loginDto, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(loginDto);
        }

        var result = await _signInManager.PasswordSignInAsync(
            loginDto.UserName, loginDto.Password, loginDto.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            // Open redirect'e karşı yalnızca site içi adreslere yönlendir
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            var user = await _signInManager.UserManager.FindByNameAsync(loginDto.UserName);
            if (user != null && await _signInManager.UserManager.IsInRoleAsync(user, AppRoles.Admin))
            {
                return RedirectToAction("ArticleList", "Article");
            }
            return RedirectToAction("Index", "Default");
        }

        ModelState.AddModelError("", result.IsLockedOut
            ? "Çok fazla hatalı deneme. Lütfen birkaç dakika sonra tekrar deneyin."
            : "Kullanıcı adı veya şifre hatalı.");
        return View(loginDto);
    }

    public IActionResult AccessDenied()
    {
        ModelState.AddModelError("", "Bu sayfaya erişim yetkiniz yok. Lütfen admin hesabıyla giriş yapın.");
        return View("Index");
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Default");
    }
}
