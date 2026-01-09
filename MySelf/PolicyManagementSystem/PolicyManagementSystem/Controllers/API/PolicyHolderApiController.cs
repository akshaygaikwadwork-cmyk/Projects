using Microsoft.AspNetCore.Mvc;
using PolicyManagementSystem.Models;
using PolicyManagementSystem.Services;

namespace PolicyManagementSystem.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolicyHolderApiController : ControllerBase
    {
        private readonly IGenericService<PolicyHolder> _holderServ;

        public PolicyHolderApiController(IGenericService<PolicyHolder> holderServ)
        {
            _holderServ = holderServ;
        }

        // GET: api/PolicyHolderApi
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var holders = await _holderServ.GetAllAsync();
            return Ok(holders);
        }
    }
}
