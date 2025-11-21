using Common.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace LicenseManagement.Web.Controllers;

public class AuthController : Controller
{
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthController(IJwtService jwtService, IConfiguration configuration)
    {
        _jwtService = jwtService;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // In production, validate credentials against database
        if (model.Email == "admin@demo.com" && model.Password == "Admin@123")
        {
            var token = _jwtService.GenerateToken(
                userId: Guid.NewGuid(),
                email: model.Email,
                tenantId: Guid.Parse("00000000-0000-0000-0000-000000000001"),
                tenantName: "Demo Tenant",
                roles: new List<string> { "TenantAdmin" }
            );

            HttpContext.Session.SetString("JwtToken", token);
            HttpContext.Session.SetString("UserEmail", model.Email);
            HttpContext.Session.SetString("UserRole", "TenantAdmin");

            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError("", "Invalid email or password");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // In production, create user in database
        TempData["Success"] = "Registration successful! Please login.";
        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}

public class LoginViewModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
}
