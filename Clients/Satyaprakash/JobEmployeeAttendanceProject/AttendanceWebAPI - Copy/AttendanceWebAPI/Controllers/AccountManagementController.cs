using AttendanceWebAPI.Models;
using AttendanceWebAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountManagementController : ControllerBase
    {
        private readonly IUserService _service;
        public AccountManagementController(IUserService serviceObj)
        {
            _service = serviceObj;
        }

        [HttpGet]
        public async Task<ActionResult<UserMaster>> CheckLoginCredential(string Email, string Password)
        {
            var userData = await _service.CheckLoginCredential(Email, Password);
            if (userData == null)
            {
                return NotFound();
            }
            return Ok(userData);
        }

        [HttpPost]
        public async Task<ActionResult> AddUser(UserMaster userMasterObj)
        {
            if (userMasterObj == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddUser(userMasterObj);
                return Ok();
            }
        }

        [HttpGet]
        [Route("GetUserDDLList")]
        public async Task<ActionResult<UserMaster>> GetUserDDLList()
        {
            var userData = await _service.GetUserDDLList();
            if (userData == null)
            {
                return NotFound();
            }
            return Ok(userData);
        }

        [HttpGet]
        [Route("GetRoleDDLList")]
        public async Task<ActionResult<RolesMaster>> GetRoleDDLList()
        {
            var RoleData = await _service.GetRoleDDLList();
            if (RoleData == null)
            {
                return NotFound();
            }
            return Ok(RoleData);
        }

        [HttpPost]
        [Route("AssignRole")]
        public async Task<ActionResult> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            if (userRoleMapping == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddRoleByUserId(userRoleMapping);
                return Ok();
            }
        }
    }
}
