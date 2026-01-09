using AttendanceWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendanceWebAPI.Services
{
    public interface IAttendService
    {
        //LoginCredentialCheck
        public Task<UserMaster> CheckLoginCredential(string email, string password);

        //Get All DDL
        public Task<List<UserMaster>> GetUserDDLList();
        public Task<List<RolesMaster>> GetRoleDDLList();
        public Task<List<ShiftReferMaster>> GetShiftRefDDLList();
        public Task<List<ControllerActionMaster>> GetContrlActionDDLList();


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
        public Task<RolesMaster> AddRole(RolesMaster email);

        //2. READ
        public Task<List<RolesMaster>> GetRolesList();

        //3. UPDATE
        public Task<RolesMaster> UpdateRole(RolesMaster userMaster);

        //4. DELETE
        public Task<RolesMaster> DeleteRole(int id);

        //5. DETAILS
        public Task<RolesMaster> GetRoleDetailsById(int id);

        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
        public Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping);



        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        public Task<ShiftReferMaster> AddShiftRefMaster(ShiftReferMaster shiftReferMaster);



        //------------------------CRUD Shift------------------------

        //1. CREATE
        public Task<Shift> AddShiftsbyShifRef(Shift shiftMaster);



        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        public Task<ControllerActionMaster> AddControllerAction(ControllerActionMaster ControActionMaster);




        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        public Task<RoleControllActionMapping> ContrlActionRoleMap(RoleControllActionMapping rolecontrollerActionMapObj);



        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        public Task<UserAttendanceLog> AddUserAttendace(UserAttendanceLog userAttendanceLog);

        //2. READ
        public Task<List<UserWorkingHour>> GetAllUserAttenListByRole();

    }
}
