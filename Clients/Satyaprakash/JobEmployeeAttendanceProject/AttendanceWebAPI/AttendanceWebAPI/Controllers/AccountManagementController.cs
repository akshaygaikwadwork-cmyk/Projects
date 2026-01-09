using AttendanceWebAPI.Models;
using AttendanceWebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Policy = "APIPolicychecker")]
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
            return Ok(userData);
        }


        //Get All DDL
        [HttpGet]
        [Route("GetUserDDLList")]
        public async Task<ActionResult<UserMaster>> GetUserDDLList()
        {
            var userData = await _service.GetUserDDLList();
            return Ok(userData);
        }

        [HttpGet]
        [Route("GetRoleDDLList")]
        public async Task<ActionResult<RolesMaster>> GetRoleDDLList()
        {
            var RoleData = await _service.GetRoleDDLList();
            return Ok(RoleData);
        }

        [HttpGet]
        [Route("GetShiftRefDDLList")]
        public async Task<ActionResult<ShiftReferMaster>> GetShiftRefDDLList()
        {
            var ShiftRefData = await _service.GetShiftRefDDLList();
            return Ok(ShiftRefData);
        }

        [HttpGet]
        [Route("GetContrlActionDDLList")]
        public async Task<ActionResult<ControllerActionMaster>> GetContrlActionDDLList()
        {
            var controlActionData = await _service.GetContrlActionDDLList();
            return Ok(controlActionData);
        }

        //------------------------CRUD UserMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddUser")]
        public async Task<ActionResult> AddUser(UserMaster userMasterObj)
        {
            var data = await _service.AddUser(userMasterObj);
            return Ok(data);
        }

        //2. READ
        [HttpGet]
        [Route("GetUserMasterData")]
        public async Task<ActionResult<UserMaster>> GetUsersList()
        {
            var userData = await _service.GetUsersList();
            return Ok(userData);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateUser")]
        public async Task<ActionResult> UpdateUser(UserMaster userMasterObj)
        {
            var data = await _service.UpdateUser(userMasterObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var data = await _service.DeleteUser(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetUserDtlById/{id}")]
        public async Task<ActionResult> GetUserDetailsById(int id)
        {
            var data = await _service.GetUserDetailsById(id);
            return Ok(data);
        }

        //------------------------CRUD RoleMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddRole")]
        public async Task<ActionResult> AddRole(RolesMaster roleMasterObj)
        {
            var result = await _service.AddRole(roleMasterObj);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetRoleMasterData")]
        public async Task<ActionResult<RolesMaster>> GetRolesList()
        {
            var roleData = await _service.GetRolesList();
            return Ok(roleData);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateRole")]
        public async Task<ActionResult> UpdateRole(RolesMaster roleMasterObj)
        {
            var data = await _service.UpdateRole(roleMasterObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteRole/{id}")]
        public async Task<ActionResult> DeleteRole(int id)
        {
            var data = await _service.DeleteRole(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetRoleDtlById/{id}")]
        public async Task<ActionResult> GetRoleDetailsById(int id)
        {
            var data = await _service.GetRoleDetailsById(id);
            return Ok(data);
        }


        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
        [HttpPost]
        [Route("AssignRole")]
        public async Task<ActionResult> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            var result = await _service.AddRoleByUserId(userRoleMapping);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetAssignRoleList")]
        public async Task<IActionResult> GetAssignRoleList()
        {
            var Data = await _service.GetAssignRoleList();
            return Ok(Data);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateAssignRole")]
        public async Task<ActionResult> UpdateAssignRole(UserRoleMapping modelObj)
        {
            var data = await _service.UpdateAssignRole(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteAssignRole/{id}")]
        public async Task<ActionResult> DeleteAssignRole(int id)
        {
            var data = await _service.DeleteAssignRole(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetAssignRoleDetById/{id}")]
        public async Task<ActionResult> GetAssignRoleDetailsById(int id)
        {
            var data = await _service.GetAssignRoleDetailsById(id);
            return Ok(data);
        }


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddShiftRef")]
        public async Task<ActionResult> AddShiftRefMaster(ShiftReferMaster shiftReferMaster)
        {
            var result = await _service.AddShiftRefMaster(shiftReferMaster);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetShiftRefList")]
        public async Task<ActionResult<ShiftReferMaster>> GetShiftRefList()
        {
            var Data = await _service.GetShiftRefList();
            return Ok(Data);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateShiftRef")]
        public async Task<ActionResult> UpdateShiftRef(ShiftReferMaster modelObj)
        {
            var data = await _service.UpdateShiftRef(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteShiftRef/{id}")]
        public async Task<ActionResult> DeleteShiftRef(int id)
        {
            var data = await _service.DeleteShiftRef(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetShiftRefDetailsById/{id}")]
        public async Task<ActionResult> GetShiftRefDetailsById(int id)
        {
            var data = await _service.GetShiftRefDetailsById(id);
            return Ok(data);
        }

        //------------------------CRUD Shift------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddShiftsbyShifRef")]
        public async Task<ActionResult> AddShiftsbyShifRef(Shift shiftMaster)
        {
            var result = await _service.AddShiftsbyShifRef(shiftMaster);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetShiftsList")]
        public async Task<ActionResult<Shift>> GetShiftsList()
        {
            var Data = await _service.GetShiftsList();
            return Ok(Data);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateShifts")]
        public async Task<ActionResult> UpdateShifts(Shift modelObj)
        {
            var data = await _service.UpdateShifts(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteShifts/{id}")]
        public async Task<ActionResult> DeleteShifts(int id)
        {
            var data = await _service.DeleteShifts(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetShiftsDetailsById/{id}")]
        public async Task<ActionResult> GetShiftsDetailsById(int id)
        {
            var data = await _service.GetShiftsDetailsById(id);
            return Ok(data);
        }


        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddControlAction")]
        public async Task<ActionResult> AddControllerAction(ControllerActionMaster ContrlActionMaster)
        {
            var result = await _service.AddControllerAction(ContrlActionMaster);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetControllerActionList")]
        public async Task<ActionResult<ControllerActionMaster>> GetControllerActionList()
        {
            var Data = await _service.GetControllerActionList();
            return Ok(Data);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateControllerAction")]
        public async Task<ActionResult> UpdateControllerAction(ControllerActionMaster modelObj)
        {
            var data = await _service.UpdateControllerAction(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteControllerAction/{id}")]
        public async Task<ActionResult> DeleteControllerAction(int id)
        {
            var data = await _service.DeleteControllerAction(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetControllerActionDetailsById/{id}")]
        public async Task<ActionResult> GetControllerActionDetailsById(int id)
        {
            var data = await _service.GetControllerActionDetailsById(id);
            return Ok(data);
        }

        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        [HttpPost]
        [Route("ContrlActionRoleMap")]
        public async Task<ActionResult> ContrlActionRoleMap(RoleControllActionMapping roleContrlActionMap)
        {
            var result = await _service.ContrlActionRoleMap(roleContrlActionMap);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("GetContrlActionRoleMapList")]
        public async Task<ActionResult<RoleControllActionMapping>> GetContrlActionRoleMapList()
        {
            var Data = await _service.GetContrlActionRoleMapList();
            return Ok(Data);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateContrlActionRoleMap")]
        public async Task<ActionResult> UpdateContrlActionRoleMap(RoleControllActionMapping modelObj)
        {
            var data = await _service.UpdateContrlActionRoleMap(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteContrlActionRoleMap/{id}")]
        public async Task<ActionResult> DeleteContrlActionRoleMap(int id)
        {
            var data = await _service.DeleteContrlActionRoleMap(id);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetContrlActionRoleMapDetailsById/{id}")]
        public async Task<ActionResult> GetContrlActionRoleMapDetailsById(int id)
        {
            var data = await _service.GetContrlActionRoleMapDetailsById(id);
            return Ok(data);
        }


        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        [HttpPost]
        [Route("AddUserAttendance")]
        public async Task<ActionResult> AddUserAttendace(UserAttendanceLog userAttendanceLog)
        {
            var result = await _service.AddUserAttendace(userAttendanceLog);
            return Ok();
        }

        //2. READ
        [HttpGet]
        [Route("AllUserAttendData")]
        public async Task<ActionResult<UserAttendanceLog>> GetAllUserAttenList()
        {
            var userAttenData = await _service.GetAllUserAttenList();
            return Ok(userAttenData);
        }

        //3. UPDATE
        [HttpPut]
        [Route("UpdateUserAttenList")]
        public async Task<ActionResult> UpdateUserAttenList(UserAttendanceLog modelObj)
        {
            var data = await _service.UpdateUserAttenList(modelObj);
            return Ok(data);
        }

        //4. DELETE
        [HttpDelete]
        [Route("DeleteUserAttenList/{id}/{deletedByUserId}")]
        public async Task<ActionResult> DeleteUserAttenList(int id, string deletedByUserId)
        {
            var data = await _service.DeleteUserAttenList(id, deletedByUserId);
            return Ok(data);
        }

        //5. DETAILS
        [HttpGet]
        [Route("GetUserAttenListDetailsById/{id}")]
        public async Task<ActionResult> GetUserAttenListDetailsById(int id)
        {
            var data = await _service.GetUserAttenListDetailsById(id);
            return Ok(data);
        }


        // View User InOut Date and Time
        [HttpGet]
        [Route("AllUserInOutAttenList")]
        public async Task<ActionResult<AttendanceInOutLog>> GetAllUserInOutAttenList()
        {
            var UserAttendInOutList = await _service.GetAllUserInOutAttenList();
            return Ok(UserAttendInOutList);
        }


        // View User Working Hours
        [HttpGet]
        [Route("AllUserWorkinghrAttenList")]
        public async Task<ActionResult<UserWorkingHour>> GetAllUserWorkinghrAttenList()
        {
            var UserworkinghrAttendList = await _service.GetAllUserWorkinghrAttenList();
            return Ok(UserworkinghrAttendList);
        }
    }
}
