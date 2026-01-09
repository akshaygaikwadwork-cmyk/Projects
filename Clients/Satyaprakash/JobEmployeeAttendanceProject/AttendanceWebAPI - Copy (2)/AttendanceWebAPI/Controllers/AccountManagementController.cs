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
        private readonly IAttendService _service;
        public AccountManagementController(IAttendService serviceObj)
        {
            _service = serviceObj;
        }


        //LoginCredentialCheck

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


        //Get All DDL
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

        [HttpGet]
        [Route("GetShiftRefDDLList")]
        public async Task<ActionResult<ShiftReferMaster>> GetShiftRefDDLList()
        {
            var ShiftRefData = await _service.GetShiftRefDDLList();
            if (ShiftRefData == null)
            {
                return NotFound();
            }
            return Ok(ShiftRefData);
        }

        [HttpGet]
        [Route("GetContrlActionDDLList")]
        public async Task<ActionResult<ControllerActionMaster>> GetContrlActionDDLList()
        {
            var controlActionData = await _service.GetContrlActionDDLList();
            if (controlActionData == null)
            {
                return NotFound();
            }
            return Ok(controlActionData);
        }

        //------------------------CRUD UserMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddUser")]
        public async Task<ActionResult> AddUser(UserMaster userMasterObj)
        {
            if (userMasterObj == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.AddUser(userMasterObj);
                return Ok(data);
            }
        }

        //2. READ
        [HttpGet]
        [Route("GetUserMasterData")]
        public async Task<ActionResult<UserMaster>> GetUsersList()
        {
            var userData = await _service.GetUsersList();
            if (userData == null)
            {
                return NotFound();
            }
            return Ok(userData);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateUser")]
        public async Task<ActionResult> UpdateUser(UserMaster userMasterObj)
        {
            if (userMasterObj == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.UpdateUser(userMasterObj);
                return Ok(data);
            }
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.DeleteUser(id);
                return Ok(data);
            }
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetUserDtlById/{id}")]
        public async Task<ActionResult> GetUserDetailsById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.GetUserDetailsById(id);
                return Ok(data);
            }
        }

        //------------------------CRUD RoleMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddRole")]
        public async Task<ActionResult> AddRole(RolesMaster roleMasterObj)
        {
            if (roleMasterObj == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddRole(roleMasterObj);
                return Ok();
            }
        }

        //2. READ
        [HttpGet]
        [Route("GetRoleMasterData")]
        public async Task<ActionResult<RolesMaster>> GetRolesList()
        {
            var roleData = await _service.GetRolesList();
            if (roleData == null)
            {
                return NotFound();
            }
            return Ok(roleData);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateRole")]
        public async Task<ActionResult> UpdateRole(RolesMaster roleMasterObj)
        {
            if (roleMasterObj == null)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.UpdateRole(roleMasterObj);
                return Ok(data);
            }
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteRole/{id}")]
        public async Task<ActionResult> DeleteRole(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.DeleteRole(id);
                return Ok(data);
            }
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetRoleDtlById/{id}")]
        public async Task<ActionResult> GetRoleDetailsById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else
            {
                var data = await _service.GetRoleDetailsById(id);
                return Ok(data);
            }
        }


        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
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


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddShiftRef")]
        public async Task<ActionResult> AddShiftRefMaster(ShiftReferMaster shiftReferMaster)
        {
            if (shiftReferMaster == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddShiftRefMaster(shiftReferMaster);
                return Ok();
            }
        }


        //------------------------CRUD Shift------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddShiftsbyShifRef")]
        public async Task<ActionResult> AddShiftsbyShifRef(Shift shiftMaster)
        {
            if (shiftMaster == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddShiftsbyShifRef(shiftMaster);
                return Ok();
            }
        }


        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddControlAction")]
        public async Task<ActionResult> AddControllerAction(ControllerActionMaster ContrlActionMaster)
        {
            if (ContrlActionMaster == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddControllerAction(ContrlActionMaster);
                return Ok();

            }
        }


        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        [HttpPost]
        [Route("ContrlActionRoleMap")]
        public async Task<ActionResult> ContrlActionRoleMap(RoleControllActionMapping roleContrlActionMap)
        {
            if (roleContrlActionMap == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.ContrlActionRoleMap(roleContrlActionMap);
                return Ok();

            }
        }


        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddUserAttendance")]
        public async Task<ActionResult> AddUserAttendace(UserAttendanceLog userAttendanceLog)
        {
            if (userAttendanceLog == null)
            {
                return BadRequest();
            }
            else
            {
                var result = await _service.AddUserAttendace(userAttendanceLog);
                return Ok();

            }
        }

        //2. READ
        [HttpGet]
        [Route("GetUserAttendData")]
        public async Task<ActionResult<UserWorkingHour>> GetAllUserAttenListByRole()
        {
            var userAttenData = await _service.GetAllUserAttenListByRole();
            if (userAttenData == null)
            {
                return NotFound();
            }
            return Ok(userAttenData);
        }
    }
}
