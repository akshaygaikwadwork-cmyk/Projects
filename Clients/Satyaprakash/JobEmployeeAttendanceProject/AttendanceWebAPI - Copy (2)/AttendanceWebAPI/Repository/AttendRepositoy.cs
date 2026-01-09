using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace AttendanceWebAPI.Repository
{
    public class AttendRepositoy : IAttendRepository
    {
        private readonly CompanyWorkingStandardContext _context;
        public AttendRepositoy(CompanyWorkingStandardContext contextObj)
        {
            _context = contextObj;
        }


        //LoginCredentialCheck
        public async Task<UserMaster> CheckLoginCredential(string? email, string? password)
        {
            var UserData = await _context.UserMasters.FirstOrDefaultAsync(i => i.Email == email && i.Password == password);
            return UserData;
        }

        //Get All DDL
        public async Task<List<UserMaster>> GetUserDDLList()
        {
            var UserDDLList = await _context.UserMasters.ToListAsync();
            return UserDDLList;
        }
        public async Task<List<RolesMaster>> GetRoleDDLList()
        {
            var RoleDDLList = await _context.RolesMasters.ToListAsync();
            return RoleDDLList;
        }
        public async Task<List<ShiftReferMaster>> GetShiftRefDDLList()
        {
            var ShidtRefDDLList = await _context.ShiftReferMasters.ToListAsync();
            return ShidtRefDDLList;
        }

        public async Task<List<ControllerActionMaster>> GetContrlActionDDLList()
        {
            var controlActionDDLList = await _context.ControllerActionMasters.ToListAsync();
            return controlActionDDLList;
        }


        //------------------------CRUD UserMaster------------------------

        //1. CREATE
        public async Task<UserMaster> AddUser(UserMaster userMaster)
        {
            if (userMaster != null)
            {
                await _context.UserMasters.AddAsync(userMaster);
                await _context.SaveChangesAsync();
            }
            return userMaster;
        }

        //2. READ
        public async Task<List<UserMaster>> GetUsersList()
        {
            var UserDetails = await _context.UserMasters.Where(x => x.IsActive == 1).ToListAsync();
            return UserDetails;
        }

        //3. UPDATE
        public async Task<UserMaster> UpdateUser(UserMaster userMaster)
        {
            var userData = await _context.UserMasters.FirstOrDefaultAsync(x => x.Id == userMaster.Id);
            if (userData != null)
            {
                _context.ChangeTracker.Clear();
                _context.Entry<UserMaster>(userMaster).State = EntityState.Modified;
                //_context.UserMasters.Update(userMaster);
                await _context.SaveChangesAsync();
            }
            return userMaster;
        }

        //4. DELETE
        public async Task<UserMaster> DeleteUser(int id)
        {
            UserMaster userMaster = new UserMaster();
            var userData = await _context.UserMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (userData != null)
            {
                userData.IsActive = 0;
                userData.ModifyOn = DateTime.Now;
                _context.UserMasters.Update(userData);
                await _context.SaveChangesAsync();
            }
            return userMaster;
        }

        //5. DETAILS
        public async Task<UserMaster> GetUserDetailsById(int id)
        {
            UserMaster userMaster = new UserMaster();
            var userData = await _context.UserMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (userData != null)
            {
                userMaster = userData;
            }
            return userMaster;
        }

        //------------------------CRUD RoleMaster------------------------

        //1. CREATE
        public async Task<RolesMaster> AddRole(RolesMaster roleMaster)
        {
            if (roleMaster != null)
            {
                await _context.RolesMasters.AddAsync(roleMaster);
                await _context.SaveChangesAsync();
            }
            return roleMaster;
        }

        //2. READ
        public async Task<List<RolesMaster>> GetRolesList()
        {
            var roleDetails = await _context.RolesMasters.Where(x => x.IsActive == 1).ToListAsync();
            return roleDetails;
        }

        //3. UPDATE
        public async Task<RolesMaster> UpdateRole(RolesMaster roleMaster)
        {
            var roleData = await _context.RolesMasters.FirstOrDefaultAsync(x => x.RoleId == roleMaster.RoleId);
            if (roleData != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.RolesMasters.Update(roleMaster);
                await _context.SaveChangesAsync();
            }
            return roleMaster;
        }

        //4. DELETE
        public async Task<RolesMaster> DeleteRole(int id)
        {
            RolesMaster roleMaster = new RolesMaster();
            var roleData = await _context.RolesMasters.FirstOrDefaultAsync(x => x.RoleId == id);
            if (roleData != null)
            {
                roleData.IsActive = 0;
                roleData.ModifyOn = DateTime.Now;
                _context.RolesMasters.Update(roleData);
                await _context.SaveChangesAsync();
            }
            return roleMaster;
        }

        //5. DETAILS
        public async Task<RolesMaster> GetRoleDetailsById(int id)
        {
            RolesMaster roleMaster = new RolesMaster();
            var roleData = await _context.RolesMasters.FirstOrDefaultAsync(x => x.RoleId == id);
            if (roleData != null)
            {
                roleMaster = roleData;
            }
            return roleMaster;
        }


        //------------------------CRUD UserRoleMapping------------------------

        //1. CREATE
        public async Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            if (userRoleMapping != null)
            {
                await _context.UserRoleMappings.AddAsync(userRoleMapping);
                await _context.SaveChangesAsync();
            }
            return userRoleMapping;
        }


        //------------------------CRUD ShiftRefMaster------------------------

        //1. CREATE
        public async Task<ShiftReferMaster> AddShiftRefMaster(ShiftReferMaster shiftReferMaster)
        {
            if (shiftReferMaster != null)
            {
                await _context.ShiftReferMasters.AddAsync(shiftReferMaster);
                await _context.SaveChangesAsync();
            }
            return shiftReferMaster;
        }


        //------------------------CRUD Shift------------------------

        //1. CREATE
        public async Task<Shift> AddShiftsbyShifRef(Shift shiftMaster)
        {
            if (shiftMaster != null)
            {
                await _context.Shifts.AddAsync(shiftMaster);
                await _context.SaveChangesAsync();
            }
            return shiftMaster;
        }


        //------------------------CRUD ControllerActionMaster------------------------

        //1. CREATE
        public async Task<ControllerActionMaster> AddControllerAction(ControllerActionMaster ContrActionMaster)
        {
            if (ContrActionMaster != null)
            {
                await _context.ControllerActionMasters.AddAsync(ContrActionMaster);
                await _context.SaveChangesAsync();
            }
            return ContrActionMaster;
        }



        //------------------------CRUD ControlActionRoleMap------------------------

        //1. CREATE
        public async Task<RoleControllActionMapping> ContrlActionRoleMap(RoleControllActionMapping roleContrActionMap)
        {
            if (roleContrActionMap != null)
            {
                await _context.RoleControllActionMappings.AddAsync(roleContrActionMap);
                await _context.SaveChangesAsync();
            }
            return roleContrActionMap;
        }


        //------------------------CRUD UserAttendanceLog------------------------

        //1. CREATE
        public async Task<UserAttendanceLog> AddUserAttendace(UserAttendanceLog userAttendanceLog)
        {
            if (userAttendanceLog != null)
            {
                await _context.UserAttendanceLogs.AddAsync(userAttendanceLog);
                await _context.SaveChangesAsync();
            }
            return userAttendanceLog;
        }

        //2. READ
        public async Task<List<UserWorkingHour>> GetAllUserAttenListByRole()
        {
            var UserAttendList = await _context.UserWorkingHours.ToListAsync();
            return UserAttendList;
        }
    }
}
