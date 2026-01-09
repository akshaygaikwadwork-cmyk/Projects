using AttendanceWebAPI.Models;

namespace AttendanceWebAPI.Services
{
    public interface IUserService
    {
        public Task<UserMaster> CheckLoginCredential(string email, string password);

        public Task<UserMaster> AddUser(UserMaster userMaster);

        public Task<List<UserMaster>> GetUserDDLList();
        public Task<List<RolesMaster>> GetRoleDDLList();
        public Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping);

    }
}
