using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace AttendanceWebAPI.Repository
{
    public class UserRepositoy : IUserRepository
    {
        private readonly CompanyWorkingStandardContext _context;
        public UserRepositoy(CompanyWorkingStandardContext contextObj)
        {
            _context = contextObj;
        }
        public async Task<UserMaster> CheckLoginCredential(string? email, string? password)
        {
            var UserData = await _context.UserMasters.FirstOrDefaultAsync(i => i.Email == email && i.Password == password);
            return UserData;
        }


        public async Task<UserMaster> AddUser(UserMaster userMaster)
        {
            if (userMaster != null)
            {
                await _context.UserMasters.AddAsync(userMaster);
                await _context.SaveChangesAsync();
            }
            return userMaster;
        }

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
        public async Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            if (userRoleMapping != null)
            {
                //UserMaster userMaster= new UserMaster();
                //userMaster.Id = (int)userRoleMapping.RoleId;
                //RolesMaster rolesMaster = new RolesMaster();
                //rolesMaster.RoleId = (int)userRoleMapping.RoleId;
                await _context.UserRoleMappings.AddAsync(userRoleMapping);
                await _context.SaveChangesAsync();
            }
            return userRoleMapping;
        }
    }
}
