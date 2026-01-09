using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using PolicyManagementSystem.Models;
using System.Net.Http.Headers;

namespace PolicyManagementSystem.Controllers.MVC;

public class PolicyController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl;

    public PolicyController(IHttpClientFactory httpClientFactory, IWebHostEnvironment env, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _env = env;
        _config = config;
        _httpClient = _httpClientFactory.CreateClient();
        _apiBaseUrl = _config["ApiBaseUrl"];
    }

    public async Task<IActionResult> Index()
    {
        var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/PolicyApi");
        if (!response.IsSuccessStatusCode)
            return View(new List<Policy>());

        var json = await response.Content.ReadAsStringAsync();
        var policies = JsonConvert.DeserializeObject<List<Policy>>(json);
        return View(policies);
    }

    public async Task<IActionResult> Create()
    {
        await PopulatePolicyHoldersAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Policy model, IFormFile file)
    {
        if (!ModelState.IsValid)
        {
            await PopulatePolicyHoldersAsync();
            return View(model);
        }

        var formData = new MultipartFormDataContent();

        if (file != null && file.Length > 0)
        {
            var fileStream = file.OpenReadStream();
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            formData.Add(fileContent, "file", file.FileName);
        }

        formData.Add(new StringContent(model.PolicyNumber), nameof(model.PolicyNumber));
        formData.Add(new StringContent(model.Type ?? ""), nameof(model.Type));
        formData.Add(new StringContent(model.StartDate.ToString("o")), nameof(model.StartDate));
        formData.Add(new StringContent(model.PolicyHolderId.ToString()), nameof(model.PolicyHolderId));

        var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/PolicyApi", formData);
        return response.IsSuccessStatusCode ? RedirectToAction("Index") : View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        await PopulatePolicyHoldersAsync();
        var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/PolicyApi/{id}");
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var model = JsonConvert.DeserializeObject<Policy>(json);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Policy model, IFormFile file)
    {
        if (!ModelState.IsValid)
        {
            await PopulatePolicyHoldersAsync();
            return View(model);
        }

        var formData = new MultipartFormDataContent();

        // Only add file if uploaded
        if (file != null && file.Length > 0)
        {
            var fileStream = file.OpenReadStream();
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
            formData.Add(fileContent, "file", file.FileName);
        }

        // Add other fields
        formData.Add(new StringContent(model.Id.ToString()), nameof(model.Id));
        formData.Add(new StringContent(model.PolicyNumber), nameof(model.PolicyNumber));
        formData.Add(new StringContent(model.Type ?? ""), nameof(model.Type));
        formData.Add(new StringContent(model.StartDate.ToString("o")), nameof(model.StartDate));
        formData.Add(new StringContent(model.PolicyHolderId.ToString()), nameof(model.PolicyHolderId));

        var response = await _httpClient.PutAsync($"{_apiBaseUrl}/api/PolicyApi/{model.Id}", formData);
        return response.IsSuccessStatusCode ? RedirectToAction("Index") : View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/PolicyApi/{id}");
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var model = JsonConvert.DeserializeObject<Policy>(json);
        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/api/PolicyApi/{id}");
        return response.IsSuccessStatusCode ? RedirectToAction("Index") : NotFound();
    }

    public async Task<IActionResult> Details(int id)
    {
        var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/PolicyApi/{id}");
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var model = JsonConvert.DeserializeObject<Policy>(json);
        return View(model);
    }

    private async Task PopulatePolicyHoldersAsync()
    {
        var response = await _httpClient.GetAsync($"{_apiBaseUrl}/api/PolicyHolderApi"); // Adjust endpoint
        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var policyHolders = JsonConvert.DeserializeObject<List<PolicyHolder>>(json);
            ViewBag.PolicyHolders = new SelectList(policyHolders, "Id", "FullName");
        }
        else
        {
            ViewBag.PolicyHolders = new SelectList(new List<PolicyHolder>(), "Id", "FullName");
        }
    }

}
