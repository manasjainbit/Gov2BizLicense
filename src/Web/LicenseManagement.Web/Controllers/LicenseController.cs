using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace LicenseManagement.Web.Controllers;

public class LicenseController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public LicenseController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Apply()
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Apply(ApplyLicenseViewModel model)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        if (!ModelState.IsValid)
            return View(model);

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var requestData = new
        {
            licenseTypeId = model.LicenseTypeId,
            applicationData = new Dictionary<string, object>
            {
                { "businessName", model.BusinessName },
                { "address", model.Address },
                { "contactNumber", model.ContactNumber }
            }
        };

        var json = JsonConvert.SerializeObject(requestData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/apply", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "License application submitted successfully!";
            return RedirectToAction("Index", "Dashboard");
        }

        var error = await response.Content.ReadAsStringAsync();
        ModelState.AddModelError("", $"Error: {error}");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(Guid id)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/{id}");

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var license = JsonConvert.DeserializeObject<LicenseDto>(content);
            return View(license);
        }

        return NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Approve(Guid id, string notes)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var requestData = new { notes };
        var json = JsonConvert.SerializeObject(requestData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/{id}/approve", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "License approved successfully!";
        }
        else
        {
            TempData["Error"] = "Failed to approve license.";
        }

        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Reject(Guid id, string reason)
    {
        var token = HttpContext.Session.GetString("JwtToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var requestData = new { reason };
        var json = JsonConvert.SerializeObject(requestData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"{_configuration["ApiGateway:BaseUrl"]}/licenses/{id}/reject", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "License rejected successfully!";
        }
        else
        {
            TempData["Error"] = "Failed to reject license.";
        }

        return RedirectToAction("Details", new { id });
    }
}

public class ApplyLicenseViewModel
{
    public Guid LicenseTypeId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
}
