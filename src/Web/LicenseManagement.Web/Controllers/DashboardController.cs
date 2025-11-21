using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace LicenseManagement.Web.Controllers;

public class DashboardController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public DashboardController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        var role = HttpContext.Session.GetString("UserRole");
        ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");
        ViewBag.UserRole = role;

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var dashboardData = new DashboardViewModel();

        try
        {
            // Get pending licenses (for admin/staff)
            if (role == "TenantAdmin" || role == "Staff")
            {
                var response = await client.GetAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/pending");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    dashboardData.PendingLicenses = JsonConvert.DeserializeObject<List<LicenseDto>>(content) ?? new List<LicenseDto>();
                }
            }

            // Get my licenses (for applicants)
            var myLicensesResponse = await client.GetAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/my-licenses");
            if (myLicensesResponse.IsSuccessStatusCode)
            {
                var content = await myLicensesResponse.Content.ReadAsStringAsync();
                dashboardData.MyLicenses = JsonConvert.DeserializeObject<List<LicenseDto>>(content) ?? new List<LicenseDto>();
            }

            // Get expiring licenses
            var expiringResponse = await client.GetAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/expiring?days=30");
            if (expiringResponse.IsSuccessStatusCode)
            {
                var content = await expiringResponse.Content.ReadAsStringAsync();
                dashboardData.ExpiringLicenses = JsonConvert.DeserializeObject<List<LicenseDto>>(content) ?? new List<LicenseDto>();
            }
        }
        catch (Exception ex)
        {
            ViewBag.Error = "Error loading dashboard data: " + ex.Message;
        }

        return View(dashboardData);
    }
}

public class DashboardViewModel
{
    public List<LicenseDto> PendingLicenses { get; set; } = new();
    public List<LicenseDto> MyLicenses { get; set; } = new();
    public List<LicenseDto> ExpiringLicenses { get; set; } = new();
    public int TotalLicenses => MyLicenses.Count;
    public int ActiveLicenses => MyLicenses.Count(l => l.IsActive);
}

public class LicenseDto
{
    public Guid Id { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string LicenseTypeName { get; set; } = string.Empty;
    public DateTime ApplicationDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsActive { get; set; }
}
