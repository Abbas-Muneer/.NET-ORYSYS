using LoanManagement.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Mvc.Controllers;

public sealed class AuthController : Controller
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("IsAuthenticated") == "true")
        {
            return RedirectToAction("Index", "LoanApplications");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var expectedUsername = _configuration["Auth:Username"] ?? "admin";
        var expectedPassword = _configuration["Auth:Password"] ?? "admin123";
        if (!string.Equals(model.Username, expectedUsername, StringComparison.Ordinal) ||
            !string.Equals(model.Password, expectedPassword, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        HttpContext.Session.SetString("IsAuthenticated", "true");
        HttpContext.Session.SetString("Username", model.Username);

        return RedirectToAction("Index", "LoanApplications");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
