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


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        public async Task<ShiftReferMaster> AddShiftRefMaster(ShiftReferMaster shiftReferMaster)
        {
            return await _repository.AddShiftRefMaster(shiftReferMaster);
        }


        //------------------------CRUD Shift------------------------

        //1. CREATE
        public async Task<Shift> AddShiftsbyShifRef(Shift shiftMaster)
        {
            return await _repository.AddShiftsbyShifRef(shiftMaster);
        }


        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        public async Task<ControllerActionMaster> AddControllerAction(ControllerActionMaster contrlActionMaster)
        {
            return await _repository.AddControllerAction(contrlActionMaster);
        }


        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        public async Task<RoleControllActionMapping> ContrlActionRoleMap(RoleControllActionMapping rolecontrlActionMap)
        {
            return await _repository.ContrlActionRoleMap(rolecontrlActionMap);
        }


        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        public async Task<UserAttendanceLog> AddUserAttendace(UserAttendanceLog userAttendanceLog)
        {
            return await _repository.AddUserAttendace(userAttendanceLog);
        }

        //2. READ
        public async Task<List<UserWorkingHour>> GetAllUserAttenListByRole()
        {
            var userAttenList = await _repository.GetAllUserAttenListByRole();
            return userAttenList;
        }
    }
}
