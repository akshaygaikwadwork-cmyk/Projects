using AttendanceWebAPI.Models;
using AttendanceWebAPI.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace AttendanceWebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        public UserService(IUserRepository repositoryObj)
        {
            _repository = repositoryObj;
        }

        public async Task<UserMaster> CheckLoginCredential(string email, string password)
        {
            return await _repository.CheckLoginCredential(email, password);
        }

        public async Task<UserMaster> AddUser(UserMaster userMaster)
        {
            return await _repository.AddUser(userMaster);
        }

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

        public async Task<UserRoleMapping> AddRoleByUserId(UserRoleMapping userRoleMapping)
        {
            return await _repository.AddRoleByUserId(userRoleMapping);
        }
    }
}
