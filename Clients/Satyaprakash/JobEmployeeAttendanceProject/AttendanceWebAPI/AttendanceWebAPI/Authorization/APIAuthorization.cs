using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AttendanceWebAPI.Authorization
{
    public class APIAuthorization : IAuthorizationRequirement
    {
        public string _policyName { get; set; }
        public APIAuthorization(string poilcyName)
        {
            _policyName = poilcyName;
        }
    }

    public class APIAuthorizationHandler : AuthorizationHandler<APIAuthorization>
    {
        readonly CompanyWorkingStandardContext _dbContext;

        public APIAuthorizationHandler(CompanyWorkingStandardContext dbContext)
        {
            _dbContext = dbContext;
        }
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, APIAuthorization requirement)
        {
            string? _controllerName = string.Empty;
            string? _actionName = string.Empty;
            string? _userName = string.Empty;

            if (requirement._policyName == "APIPolicychecker")
            {
                try
                {
                    var user = context.User;
                    if (!user.HasClaim(u => u.Type == ClaimTypes.NameIdentifier))
                    {
                        return Task.CompletedTask;
                    }
                    _userName = user.Identity?.Name;
                    var _context = context.Resource as DefaultHttpContext;
                    if (_context != null)
                    {
                        _controllerName = _context.GetRouteValue("controller")?.ToString();
                        _actionName = _context.GetRouteValue("action")?.ToString();

                        var userData = (from um in _dbContext.UserMasters
                                        where um.Name == _userName
                                        select new
                                        {
                                             UserId = um.Id   
                                        }).ToList();

                        var roleData =(
                                    from um in userData
                                    join urm in _dbContext.UserRoleMappings 
                                    on um.UserId equals urm.UserId
                                    select new
                                    {
                                        RoleId = urm.RoleId
                                    }).ToList();

                        var controlActionData = (
                                   from cam in _dbContext.ControllerActionMasters
                                   where cam.ControllerName == _controllerName
                                   && cam.ActionMethodName == _actionName
                                   select new
                                   {
                                       ContrActionId = cam.Id
                                   }).ToList();

                        var queryData = (
                                    from rd in roleData
                                    join urm in _dbContext.RoleControllActionMappings
                                    on rd.RoleId equals urm.RoleId
                                    join cam in controlActionData
                                    on urm.ContrActionId equals cam.ContrActionId
                                    select new
                                    {
                                        RoleId = urm.RoleId
                                    }).ToList();

                        if(queryData.Count > 0)
                        {
                            context.Succeed(requirement);
                        }

                    }
                }
                catch (Exception ex)
                {
                    string message = ex.Message;
                }
            }
            return Task.CompletedTask;
        }
    }


}
