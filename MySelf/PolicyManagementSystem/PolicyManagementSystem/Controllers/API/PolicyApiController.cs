using Microsoft.AspNetCore.Mvc;
using PolicyManagementSystem.Models;
using PolicyManagementSystem.Services;

namespace PolicyManagementSystem.Controllers.API;

[Route("api/[controller]")]
[ApiController]
public class PolicyApiController : ControllerBase
{
    private readonly IGenericService<Policy> _policyServ;
    private readonly IWebHostEnvironment _env;

    public PolicyApiController(IGenericService<Policy> policyServ, IWebHostEnvironment env)
    {
        _policyServ = policyServ;
        _env = env;
    }

    // GET: api/PolicyApi
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var policies = await _policyServ.GetAllAsync();
        return Ok(policies);
    }

    // GET: api/PolicyApi/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var policy = await _policyServ.GetByIdAsync(id);
        return policy == null ? NotFound() : Ok(policy);
    }

    // POST: api/PolicyApi
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] Policy policy, IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            policy.DocumentPath = "/uploads/" + fileName;
        }

        await _policyServ.AddAsync(policy);
        await _policyServ.SaveAsync();
        return Ok(policy);
    }

    // PUT: api/PolicyApi/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] Policy policy, IFormFile file)
    {
        if (id != policy.Id) return BadRequest();

        var existingPolicy = await _policyServ.GetByIdAsync(id);
        if (existingPolicy == null) return NotFound();

        existingPolicy.PolicyNumber = policy.PolicyNumber;
        existingPolicy.Type = policy.Type;
        existingPolicy.StartDate = policy.StartDate;
        existingPolicy.PolicyHolderId = policy.PolicyHolderId;

        if (file != null && file.Length > 0)
        {
            // Save new file and set path
            var path = Path.Combine("wwwroot/uploads", file.FileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            existingPolicy.DocumentPath = "/uploads/" + file.FileName;
        }
        // Else keep existing DocumentPath

        _policyServ.Update(existingPolicy);
        await _policyServ.SaveAsync();
        return NoContent();
    }

    // DELETE: api/PolicyApi/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _policyServ.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        await _policyServ.DeleteAsync(id);
        await _policyServ.SaveAsync();
        return NoContent();
    }

}
