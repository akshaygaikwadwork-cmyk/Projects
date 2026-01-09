using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceWebAPI.Repository
{
    public interface IAttendRepository
    {
        //LoginCredentialCheck
        public Task<UserMaster> CheckLoginCredential(string email, string password);

        //Get All DDL
        public Task<List<UserMaster>> GetUserDDLList();
        public Task<List<RolesMaster>> GetRoleDDLList();

        public Task<List<ControllerActionMaster>> GetContrlActionDDLList();
        public Task<List<ShiftReferMaster>> GetShiftRefDDLList();



        //------------------------CRUD UserMaster------------------------

        //1. CREATE
        public Task<UserMaster> AddUser(UserMaster userMaster);

        //2. READ
        public Task<List<UserMaster>> GetUsersList();

        //3. UPDATE
        public Task<UserMaster> UpdateUser(UserMaster userMaster);

        //4. DELETE
        public Task<UserMaster> DeleteUser(int id);

        //5. DETAILS
        public Task<UserMaster> GetUserDetailsById(int id);


        //------------------------CRUD RoleMaster------------------------

        //1. CREATE
        public Task<RolesMaster> AddRole(RolesMaster rolesMaster);

        //2. READ
        public Task<List<RolesMaster>> GetRolesList();

        //3. UPDATE
        public Task<RolesMaster> UpdateRole(RolesMaster rolesMaster);

        //4. DELETE
        public Task<RolesMaster> DeleteRole(int id);

        //5. DETAILS
        public Task<RolesMaster> GetRoleDetailsById(int id);


        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
        public Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping);

        //2. READ
        public Task<List<UserRoleMapping>> GetAssignRoleList();

        //3. UPDATE
        public Task<UserRoleMapping> UpdateAssignRole(UserRoleMapping userRoleMapping);

        //4. DELETE
        public Task<UserRoleMapping> DeleteAssignRole(int id);

        //5. DETAILS
        public Task<UserRoleMapping> GetAssignRoleDetailsById(int id);


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        public Task<ShiftReferMaster> AddShiftRefMaster(ShiftReferMaster shiftReferMaster);

        //2. READ
        public Task<List<ShiftReferMaster>> GetShiftRefList();

        //3. UPDATE
        public Task<ShiftReferMaster> UpdateShiftRef(ShiftReferMaster shiftReferMaster);

        //4. DELETE
        public Task<ShiftReferMaster> DeleteShiftRef(int id);

        //5. DETAILS
        public Task<ShiftReferMaster> GetShiftRefDetailsById(int id);


        //------------------------CRUD Shift------------------------

        //1. CREATE
        public Task<Shift> AddShiftsbyShifRef(Shift shiftMaster);

        //2. READ
        public Task<List<Shift>> GetShiftsList();

        //3. UPDATE
        public Task<Shift> UpdateShifts(Shift shiftMaster);

        //4. DELETE
        public Task<Shift> DeleteShifts(int id);

        //5. DETAILS
        public Task<Shift> GetShiftsDetailsById(int id);

        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        public Task<ControllerActionMaster> AddControllerAction(ControllerActionMaster controllerActionMaster);

        //2. READ
        public Task<List<ControllerActionMaster>> GetControllerActionList();

        //3. UPDATE
        public Task<ControllerActionMaster> UpdateControllerAction(ControllerActionMaster controllerActionMaster);

        //4. DELETE
        public Task<ControllerActionMaster> DeleteControllerAction(int id);

        //5. DETAILS
        public Task<ControllerActionMaster> GetControllerActionDetailsById(int id);


        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        public Task<RoleControllActionMapping> ContrlActionRoleMap(RoleControllActionMapping rolecontrollerActionMapObj);

        //2. READ
        public Task<List<RoleControllActionMapping>> GetContrlActionRoleMapList();

        //3. UPDATE
        public Task<RoleControllActionMapping> UpdateContrlActionRoleMap(RoleControllActionMapping rolecontrollerActionMapObj);

        //4. DELETE
        public Task<RoleControllActionMapping> DeleteContrlActionRoleMap(int id);

        //5. DETAILS
        public Task<RoleControllActionMapping> GetContrlActionRoleMapDetailsById(int id);

        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        public Task<UserAttendanceLog> AddUserAttendace(UserAttendanceLog userAttendanceLog);

        //2. READ
        public Task<List<UserAttendanceLog>> GetAllUserAttenList();

        //3. UPDATE
        public Task<UserAttendanceLog> UpdateUserAttenList(UserAttendanceLog userAttendanceLog);

        //4. DELETE
        public Task<UserAttendanceLog> DeleteUserAttenList(int id, string deletedByUserId);

        //5. DETAILS
        public Task<UserAttendanceLog> GetUserAttenListDetailsById(int id);

        // View User InOut Date and Time
        public Task<List<AttendanceInOutLog>> GetAllUserInOutAttenList();

        // View User Working Hours
        public Task<List<UserWorkingHour>> GetAllUserWorkinghrAttenList();
    }
}
