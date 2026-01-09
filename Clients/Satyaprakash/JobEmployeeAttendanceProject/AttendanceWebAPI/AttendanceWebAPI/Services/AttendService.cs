using AttendanceWebAPI.Models;
using AttendanceWebAPI.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace AttendanceWebAPI.Services
{
    public class AttendService : IAttendService
    {
        private readonly IAttendRepository _repository;
        public AttendService(IAttendRepository repositoryObj)
        {
            _repository = repositoryObj;
        }

        //LoginCredentialCheck
        public async Task<UserMaster> CheckLoginCredential(string email, string password)
        {
            return await _repository.CheckLoginCredential(email, password);
        }

        //Get All DDL
        public async Task<List<UserMaster>> GetUserDDLList()
        {
            var UserDDLList = await _repository.GetUserDDLList();
            return UserDDLList;
        }

        public async Task<List<RolesMaster>> GetRoleDDLList()
        {
            var RoleDDLList = await _repository.GetRoleDDLList();
            return RoleDDLList;
        }

        public async Task<List<ShiftReferMaster>> GetShiftRefDDLList()
        {
            var ShiftRefDDLList = await _repository.GetShiftRefDDLList();
            return ShiftRefDDLList;
        }
        public async Task<List<ControllerActionMaster>> GetContrlActionDDLList()
        {
            var controlActionDDLList = await _repository.GetContrlActionDDLList();
            return controlActionDDLList;
        }

        //------------------------CRUD UserMaster------------------------

        //1. CREATE
        public async Task<UserMaster> AddUser(UserMaster userMaster)
        {
            return await _repository.AddUser(userMaster);
        }

        //2. READ
        public async Task<List<UserMaster>> GetUsersList()
        {
            return await _repository.GetUsersList();
        }

        //3. UPDATE
        public async Task<UserMaster> UpdateUser(UserMaster userMaster)
        {
            return await _repository.UpdateUser(userMaster);
        }

        //4. DELETE
        public async Task<UserMaster> DeleteUser(int id)
        {
            return await _repository.DeleteUser(id);
        }

        //5. DETAILS
        public async Task<UserMaster> GetUserDetailsById(int id)
        {
            return await _repository.GetUserDetailsById(id);
        }


        //------------------------CRUD RoleMaster------------------------

        //1. CREATE
        public async Task<RolesMaster> AddRole(RolesMaster roleMaster)
        {
            return await _repository.AddRole(roleMaster);
        }

        //2. READ
        public async Task<List<RolesMaster>> GetRolesList()
        {
            return await _repository.GetRolesList();
        }

        //3. UPDATE
        public async Task<RolesMaster> UpdateRole(RolesMaster roleMaster)
        {
            return await _repository.UpdateRole(roleMaster);
        }

        //4. DELETE
        public async Task<RolesMaster> DeleteRole(int id)
        {
            return await _repository.DeleteRole(id);
        }

        //5. DETAILS
        public async Task<RolesMaster> GetRoleDetailsById(int id)
        {
            return await _repository.GetRoleDetailsById(id);
        }


        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
        public async Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            return await _repository.AddRoleByUserId(userRoleMapping);
        }

        //2. READ
        public async Task<List<UserRoleMapping>> GetAssignRoleList()
        {
            return await _repository.GetAssignRoleList();
        }

        //3. UPDATE
        public async Task<UserRoleMapping> UpdateAssignRole(UserRoleMapping modelObj)
        {
            return await _repository.UpdateAssignRole(modelObj);
        }

        //4. DELETE
        public async Task<UserRoleMapping> DeleteAssignRole(int id)
        {
            return await _repository.DeleteAssignRole(id);
        }

        //5. DETAILS
        public async Task<UserRoleMapping> GetAssignRoleDetailsById(int id)
        {
            return await _repository.GetAssignRoleDetailsById(id);
        }


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        public async Task<ShiftReferMaster> AddShiftRefMaster(ShiftReferMaster shiftReferMaster)
        {
            return await _repository.AddShiftRefMaster(shiftReferMaster);
        }

        //2. READ
        public async Task<List<ShiftReferMaster>> GetShiftRefList()
        {
            return await _repository.GetShiftRefList();
        }

        //3. UPDATE
        public async Task<ShiftReferMaster> UpdateShiftRef(ShiftReferMaster modelObj)
        {
            return await _repository.UpdateShiftRef(modelObj);
        }

        //4. DELETE
        public async Task<ShiftReferMaster> DeleteShiftRef(int id)
        {
            return await _repository.DeleteShiftRef(id);
        }

        //5. DETAILS
        public async Task<ShiftReferMaster> GetShiftRefDetailsById(int id)
        {
            return await _repository.GetShiftRefDetailsById(id);
        }

        //------------------------CRUD Shift------------------------

        //1. CREATE
        public async Task<Shift> AddShiftsbyShifRef(Shift shiftMaster)
        {
            return await _repository.AddShiftsbyShifRef(shiftMaster);
        }

        //2. READ
        public async Task<List<Shift>> GetShiftsList()
        {
            return await _repository.GetShiftsList();
        }

        //3. UPDATE
        public async Task<Shift> UpdateShifts(Shift modelObj)
        {
            return await _repository.UpdateShifts(modelObj);
        }

        //4. DELETE
        public async Task<Shift> DeleteShifts(int id)
        {
            return await _repository.DeleteShifts(id);
        }

        //5. DETAILS
        public async Task<Shift> GetShiftsDetailsById(int id)
        {
            return await _repository.GetShiftsDetailsById(id);
        }


        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        public async Task<ControllerActionMaster> AddControllerAction(ControllerActionMaster contrlActionMaster)
        {
            return await _repository.AddControllerAction(contrlActionMaster);
        }

        //2. READ
        public async Task<List<ControllerActionMaster>> GetControllerActionList()
        {
            return await _repository.GetControllerActionList();
        }

        //3. UPDATE
        public async Task<ControllerActionMaster> UpdateControllerAction(ControllerActionMaster contrlActionMaster)
        {
            return await _repository.UpdateControllerAction(contrlActionMaster);
        }

        //4. DELETE
        public async Task<ControllerActionMaster> DeleteControllerAction(int id)
        {
            return await _repository.DeleteControllerAction(id);
        }

        //5. DETAILS
        public async Task<ControllerActionMaster> GetControllerActionDetailsById(int id)
        {
            return await _repository.GetControllerActionDetailsById(id);
        }

        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        public async Task<RoleControllActionMapping> ContrlActionRoleMap(RoleControllActionMapping rolecontrlActionMap)
        {
            return await _repository.ContrlActionRoleMap(rolecontrlActionMap);
        }

        //2. READ
        public async Task<List<RoleControllActionMapping>> GetContrlActionRoleMapList()
        {
            return await _repository.GetContrlActionRoleMapList();
        }

        //3. UPDATE
        public async Task<RoleControllActionMapping> UpdateContrlActionRoleMap(RoleControllActionMapping rolecontrlActionMap)
        {
            return await _repository.UpdateContrlActionRoleMap(rolecontrlActionMap);
        }

        //4. DELETE
        public async Task<RoleControllActionMapping> DeleteContrlActionRoleMap(int id)
        {
            return await _repository.DeleteContrlActionRoleMap(id);
        }

        //5. DETAILS
        public async Task<RoleControllActionMapping> GetContrlActionRoleMapDetailsById(int id)
        {
            return await _repository.GetContrlActionRoleMapDetailsById(id);
        }

        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        public async Task<UserAttendanceLog> AddUserAttendace(UserAttendanceLog userAttendanceLog)
        {
            return await _repository.AddUserAttendace(userAttendanceLog);
        }

        //2. READ
        public async Task<List<UserAttendanceLog>> GetAllUserAttenList()
        {
            var userAttenList = await _repository.GetAllUserAttenList();
            return userAttenList;
        }

        //3. UPDATE
        public async Task<UserAttendanceLog> UpdateUserAttenList(UserAttendanceLog userAttendanceLog)
        {
            return await _repository.UpdateUserAttenList(userAttendanceLog);
        }

        //4. DELETE
        public async Task<UserAttendanceLog> DeleteUserAttenList(int id, string deletedByUserId)
        {
            return await _repository.DeleteUserAttenList(id, deletedByUserId);
        }

        //5. DETAILS
        public async Task<UserAttendanceLog> GetUserAttenListDetailsById(int id)
        {
            return await _repository.GetUserAttenListDetailsById(id);
        }

        // View User InOut Date and Time
        public async Task<List<AttendanceInOutLog>> GetAllUserInOutAttenList()
        {
            var UserAttendInOutList = await _repository.GetAllUserInOutAttenList();
            return UserAttendInOutList;
        }

        // View User Working Hours
        public async Task<List<UserWorkingHour>> GetAllUserWorkinghrAttenList()
        {
            var UserworkinghrAttendList = await _repository.GetAllUserWorkinghrAttenList();
            return UserworkinghrAttendList;
        }
    }
}
