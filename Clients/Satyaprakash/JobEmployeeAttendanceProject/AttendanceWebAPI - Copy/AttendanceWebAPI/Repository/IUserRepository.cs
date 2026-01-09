using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceWebAPI.Repository
{
    public interface IUserRepository
    {
        public Task<UserMaster> CheckLoginCredential(string email, string password);

        public Task<UserMaster> AddUser(UserMaster email);

        public Task<List<UserMaster>> GetUserDDLList();
        public Task<List<RolesMaster>> GetRoleDDLList();

        public Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping);
    }
}
