using AttendanceWebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Identity;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Security.Cryptography;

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
            if (UserData != null)
            {
                return UserData;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //Get All DDL
        public async Task<List<UserMaster>> GetUserDDLList()
        {
            var UserDDLList = await _context.UserMasters.ToListAsync();
            if (UserDDLList != null)
            {
                return UserDDLList;
            }
            else
            {
                throw new NullReferenceException();
            }
        }
        public async Task<List<RolesMaster>> GetRoleDDLList()
        {
            var RoleDDLList = await _context.RolesMasters.ToListAsync();
            if (RoleDDLList != null)
            {
                return RoleDDLList;
            }
            else
            {
                throw new NullReferenceException();
            }
        }
        public async Task<List<ShiftReferMaster>> GetShiftRefDDLList()
        {
            var ShidtRefDDLList = await _context.ShiftReferMasters.ToListAsync();
            if (ShidtRefDDLList != null)
            {
                return ShidtRefDDLList;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        public async Task<List<ControllerActionMaster>> GetContrlActionDDLList()
        {
            var controlActionDDLList = await _context.ControllerActionMasters.ToListAsync();
            if (controlActionDDLList != null)
            {
                return controlActionDDLList;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return userMaster;
        }

        //2. READ
        public async Task<List<UserMaster>> GetUsersList()
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.UserMasters
             on Convert.ToString(t1.Id) equals t2.CreatedBy
             where t2.IsActive == 1
             select new
             {
                 Id = t2.Id,
                 Name = t2.Name,
                 Email = t2.Email,
                 Password = t2.Password,
                 Address = t2.Address,
                 Phone = t2.Phone,
                 CreatedOn = t2.CreatedOn,
                 CreatedBy = t2.CreatedBy,
                 CreatedByUserName = t1.Name
             }).ToList();

            List<UserMaster> ListObj = new List<UserMaster>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    UserMaster obj = new UserMaster();
                    obj.Id = t.Id;
                    obj.Name = t.Name;
                    obj.Email = t.Email;
                    obj.Password = t.Password;
                    obj.Address = t.Address;
                    obj.Phone = t.Phone;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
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
            else
            {
                throw new NullReferenceException();
            }
            return userMaster;
        }

        //5. DETAILS
        public async Task<UserMaster> GetUserDetailsById(int id)
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.UserMasters
             on Convert.ToString(t1.Id) equals t2.CreatedBy
             where t2.IsActive == 1
             && t2.Id == id
             select new
             {
                 Id = t2.Id,
                 Name = t2.Name,
                 Email = t2.Email,
                 Password = t2.Password,
                 Address = t2.Address,
                 Phone = t2.Phone,
                 CreatedOn = t2.CreatedOn,
                 CreatedBy = t2.CreatedBy,
                 CreatedByUserName = t1.Name
             }).ToList();

            UserMaster obj = new UserMaster();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.Id = t.Id;
                    obj.Name = t.Name;
                    obj.Email = t.Email;
                    obj.Password = t.Password;
                    obj.Address = t.Address;
                    obj.Phone = t.Phone;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return roleMaster;
        }

        //2. READ
        public async Task<List<RolesMaster>> GetRolesList()
        {
            var query = (
             from t1 in _context.RolesMasters
             join t2 in _context.UserMasters
             on t1.CreatedBy equals Convert.ToString(t2.Id)
             where t1.IsActive == 1
             select new
             {
                 RoleId = t1.RoleId,
                 RoleName = t1.RoleName,
                 CreatedOn = t1.CreatedOn,
                 CreatedBy = t1.CreatedBy,
                 ModifyOn = t1.ModifyOn,
                 ModifyBy = t1.ModifyBy,
                 CreatedByUserName = t2.Name
             }).ToList();


            List<RolesMaster> ListObj = new List<RolesMaster>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    RolesMaster obj = new RolesMaster();
                    obj.RoleId = t.RoleId;
                    obj.RoleName = t.RoleName;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.ModifyOn = t.ModifyOn;
                    obj.ModifyBy = t.ModifyBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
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
            else
            {
                throw new NullReferenceException();
            }
            return roleMaster;
        }

        //5. DETAILS
        public async Task<RolesMaster> GetRoleDetailsById(int id)
        {
            var query = (
             from t1 in _context.RolesMasters
             join t2 in _context.UserMasters
             on t1.CreatedBy equals Convert.ToString(t2.Id)
             where t1.IsActive == 1
             && t1.RoleId == id
             select new
             {
                 RoleId = t1.RoleId,
                 RoleName = t1.RoleName,
                 CreatedOn = t1.CreatedOn,
                 CreatedBy = t1.CreatedBy,
                 ModifyOn = t1.ModifyOn,
                 ModifyBy = t1.ModifyBy,
                 CreatedByUserName = t2.Name
             }).ToList();

            RolesMaster obj = new RolesMaster();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.RoleId = t.RoleId;
                    obj.RoleName = t.RoleName;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.ModifyOn = t.ModifyOn;
                    obj.ModifyBy = t.ModifyBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return userRoleMapping;
        }

        //2. READ
        public async Task<List<UserRoleMapping>> GetAssignRoleList()
        {
            var query = (
                        from t1 in _context.UserMasters
                        join t2 in _context.UserRoleMappings
                        on t1.Id equals t2.UserId
                        join t3 in _context.RolesMasters
                        on t2.RoleId equals t3.RoleId
                        select new
                        {
                            UrmId = t2.Urmid,
                            UserId = t1.Id,
                            UserName = t1.Name,
                            RoleId = t2.RoleId,
                            RolName = t3.RoleName,
                        }).ToList();
            List<UserRoleMapping> userRoleList = new List<UserRoleMapping>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    UserRoleMapping roleList = new UserRoleMapping();
                    roleList.Urmid = t.UrmId;
                    roleList.UserId = t.UserId;
                    roleList.UserName = t.UserName;
                    roleList.RoleId = t.RoleId;
                    roleList.RoleName = t.RolName;
                    userRoleList.Add(roleList);
                }
                return userRoleList;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<UserRoleMapping> UpdateAssignRole(UserRoleMapping obj)
        {
            var Details = await _context.UserRoleMappings.FirstOrDefaultAsync(x => x.Urmid == obj.Urmid);
            if (Details != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.UserRoleMappings.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<UserRoleMapping> DeleteAssignRole(int id)
        {
            UserRoleMapping Details = new UserRoleMapping();
            var Data = await _context.UserRoleMappings.FirstOrDefaultAsync(x => x.Urmid == id);
            if (Data != null)
            {
                _context.UserRoleMappings.Remove(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<UserRoleMapping> GetAssignRoleDetailsById(int id)
        {
            var query = (
                        from t1 in _context.UserMasters
                        join t2 in _context.UserRoleMappings
                        on t1.Id equals t2.UserId
                        join t3 in _context.RolesMasters
                        on t2.RoleId equals t3.RoleId
                        where t2.Urmid == id
                        select new
                        {
                            UrmId = t2.Urmid,
                            UserId = t1.Id,
                            UserName = t1.Name,
                            RoleId = t2.RoleId,
                            RolName = t3.RoleName,
                        }).ToList();
            UserRoleMapping roleList = new UserRoleMapping();
            if (query != null)
            {
                foreach (var t in query)
                {
                    roleList.Urmid = t.UrmId;
                    roleList.UserId = t.UserId;
                    roleList.UserName = t.UserName;
                    roleList.RoleId = t.RoleId;
                    roleList.RoleName = t.RolName;
                }
                return roleList;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return shiftReferMaster;
        }

        //2. READ
        public async Task<List<ShiftReferMaster>> GetShiftRefList()
        {
            var Details = await _context.ShiftReferMasters.Where(x => x.IsActive == 1).ToListAsync();
            if (Details != null)
            {
                return Details;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<ShiftReferMaster> UpdateShiftRef(ShiftReferMaster obj)
        {
            var Details = await _context.ShiftReferMasters.FirstOrDefaultAsync(x => x.Id == obj.Id);
            if (Details != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.ShiftReferMasters.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<ShiftReferMaster> DeleteShiftRef(int id)
        {
            ShiftReferMaster Details = new ShiftReferMaster();
            var Data = await _context.ShiftReferMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                Data.IsActive = 0;
                _context.ShiftReferMasters.Update(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<ShiftReferMaster> GetShiftRefDetailsById(int id)
        {
            ShiftReferMaster Details = new ShiftReferMaster();
            var Data = await _context.ShiftReferMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                Details = Data;
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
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
            else
            {
                throw new NullReferenceException();
            }
            return shiftMaster;
        }

        //2. READ
        public async Task<List<Shift>> GetShiftsList()
        {
            var query = (
             from t1 in _context.ShiftReferMasters
             join t2 in _context.Shifts
             on t1.Id equals t2.ShiftsReferenceId
             where t1.IsActive == 1
             select new
             {
                 Id = t2.Id,
                 StartsFrom = t2.StartsFrom,
                 EndsAt = t2.EndsAt,
                 ShiftsReferenceId = t2.ShiftsReferenceId,
                 ShiftName = t1.ShiftName
             }).ToList();


            List<Shift> ListObj = new List<Shift>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    Shift obj = new Shift();
                    obj.Id = t.Id;
                    obj.StartsFrom = t.StartsFrom;
                    obj.EndsAt = t.EndsAt;
                    obj.ShiftsReferenceId = t.ShiftsReferenceId;
                    obj.ShiftName = t.ShiftName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<Shift> UpdateShifts(Shift obj)
        {
            var Details = await _context.Shifts.FirstOrDefaultAsync(x => x.Id == obj.Id);
            if (Details != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.Shifts.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<Shift> DeleteShifts(int id)
        {
            Shift Details = new Shift();
            var Data = await _context.Shifts.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                Data.IsActive = 0;
                _context.Shifts.Update(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<Shift> GetShiftsDetailsById(int id)
        {
            var query = (
             from t1 in _context.ShiftReferMasters
             join t2 in _context.Shifts
             on t1.Id equals t2.ShiftsReferenceId
             where t1.IsActive == 1
             && t2.Id == id
             select new
             {
                 Id = t2.Id,
                 StartsFrom = t2.StartsFrom,
                 EndsAt = t2.EndsAt,
                 ShiftsReferenceId = t2.ShiftsReferenceId,
                 ShiftName = t1.ShiftName
             }).ToList();

            Shift obj = new Shift();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.Id = t.Id;
                    obj.StartsFrom = t.StartsFrom;
                    obj.EndsAt = t.EndsAt;
                    obj.ShiftsReferenceId = t.ShiftsReferenceId;
                    obj.ShiftName = t.ShiftName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return ContrActionMaster;
        }

        //2. READ
        public async Task<List<ControllerActionMaster>> GetControllerActionList()
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.ControllerActionMasters
             on (t1.Id).ToString() equals t2.CreatedBy
             where t1.IsActive == 1
             select new
             {
                 Id = t2.Id,
                 ControllerName = t2.ControllerName,
                 ActionMethodName = t2.ActionMethodName,
                 CreatedOn = t2.CreatedOn,
                 CreatedBy = t2.CreatedBy,
                 ModifyBy = t2.ModifyBy,
                 ModifyOn = t2.ModifyOn,
                 CreatedByUserName = t1.Name
             }).ToList();


            List<ControllerActionMaster> ListObj = new List<ControllerActionMaster>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    ControllerActionMaster obj = new ControllerActionMaster();
                    obj.Id = t.Id;
                    obj.ControllerName = t.ControllerName;
                    obj.ActionMethodName = t.ActionMethodName;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.ModifyBy = t.ModifyBy;
                    obj.ModifyOn = t.ModifyOn;
                    obj.CreatedByUserName = t.CreatedByUserName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<ControllerActionMaster> UpdateControllerAction(ControllerActionMaster obj)
        {
            var Details = await _context.ControllerActionMasters.FirstOrDefaultAsync(x => x.Id == obj.Id);
            if (Details != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.ControllerActionMasters.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<ControllerActionMaster> DeleteControllerAction(int id)
        {
            ControllerActionMaster Details = new ControllerActionMaster();
            var Data = await _context.ControllerActionMasters.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                Data.IsActive = 0;
                Data.ModifyOn = DateTime.Now;
                _context.ControllerActionMasters.Update(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<ControllerActionMaster> GetControllerActionDetailsById(int id)
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.ControllerActionMasters
             on (t1.Id).ToString() equals t2.CreatedBy
             where t1.IsActive == 1
             && t2.Id == id
             select new
             {
                 Id = t2.Id,
                 ControllerName = t2.ControllerName,
                 ActionMethodName = t2.ActionMethodName,
                 CreatedOn = t2.CreatedOn,
                 CreatedBy = t2.CreatedBy,
                 ModifyBy = t2.ModifyBy,
                 ModifyOn = t2.ModifyOn,
                 CreatedByUserName = t1.Name
             }).ToList();


            ControllerActionMaster obj = new ControllerActionMaster();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.Id = t.Id;
                    obj.ControllerName = t.ControllerName;
                    obj.ActionMethodName = t.ActionMethodName;
                    obj.CreatedOn = t.CreatedOn;
                    obj.CreatedBy = t.CreatedBy;
                    obj.ModifyBy = t.ModifyBy;
                    obj.ModifyOn = t.ModifyOn;
                    obj.CreatedByUserName = t.CreatedByUserName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return roleContrActionMap;
        }

        //2. READ
        public async Task<List<RoleControllActionMapping>> GetContrlActionRoleMapList()
        {
            var query = (
             from t1 in _context.RoleControllActionMappings
             join t2 in _context.ControllerActionMasters
             on t1.ContrActionId equals t2.Id
             join t3 in _context.RolesMasters
             on t1.RoleId equals t3.RoleId
             select new
             {
                 Id = t2.Id,
                 RoleId = t1.RoleId,
                 ContrActionId = t1.ContrActionId,
                 ControllerActionName = t2.ControllerName + '/' + t2.ActionMethodName,
                 RoleName = t3.RoleName
             }).ToList();


            List<RoleControllActionMapping> ListObj = new List<RoleControllActionMapping>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    RoleControllActionMapping obj = new RoleControllActionMapping();
                    obj.Id = t.Id;
                    obj.RoleId = t.RoleId;
                    obj.ContrActionId = t.ContrActionId;
                    obj.ControllerActionName = t.ControllerActionName;
                    obj.RoleName = t.RoleName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<RoleControllActionMapping> UpdateContrlActionRoleMap(RoleControllActionMapping obj)
        {
            var Details = await _context.RoleControllActionMappings.FirstOrDefaultAsync(x => x.Id == obj.Id);
            if (Details != null)
            {
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.RoleControllActionMappings.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<RoleControllActionMapping> DeleteContrlActionRoleMap(int id)
        {
            RoleControllActionMapping Details = new RoleControllActionMapping();
            var Data = await _context.RoleControllActionMappings.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                _context.RoleControllActionMappings.Remove(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<RoleControllActionMapping> GetContrlActionRoleMapDetailsById(int id)
        {
            var query = (
             from t1 in _context.RoleControllActionMappings
             join t2 in _context.ControllerActionMasters
             on t1.ContrActionId equals t2.Id
             join t3 in _context.RolesMasters
             on t1.RoleId equals t3.RoleId
             where t1.Id == id
             select new
             {
                 Id = t2.Id,
                 RoleId = t1.RoleId,
                 ContrActionId = t1.ContrActionId,
                 ControllerActionName = t2.ControllerName + '/' + t2.ActionMethodName,
                 RoleName = t3.RoleName
             }).ToList();

            RoleControllActionMapping obj = new RoleControllActionMapping();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.Id = t.Id;
                    obj.RoleId = t.RoleId;
                    obj.ContrActionId = t.ContrActionId;
                    obj.ControllerActionName = t.ControllerActionName;
                    obj.RoleName = t.RoleName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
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
            else
            {
                throw new NullReferenceException();
            }
            return userAttendanceLog;
        }

        //2. READ
        public async Task<List<UserAttendanceLog>> GetAllUserAttenList()
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.UserAttendanceLogs
             on t1.Id equals t2.UserId
             where t2.UserId == t1.Id
             && t2.CreatedBy == t1.Id.ToString()
             && t2.IsDeleted == 0
             select new
             {
                 Id = t2.Id,
                 UserId = t2.UserId,
                 UserName = t1.Name,
                 AttenDate = t2.AttenDate,
                 AttenTime = t2.AttenTime,
                 CreatedBy = t2.CreatedBy,
                 CreatedByUserName = t1.Name,
             }).ToList();

            List<UserAttendanceLog> ListObj = new List<UserAttendanceLog>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    UserAttendanceLog obj = new UserAttendanceLog();
                    obj.Id = t.Id;
                    obj.UserId = t.UserId;
                    obj.UserName = t.UserName;
                    obj.AttenDate = t.AttenDate;
                    obj.AttenTime = t.AttenTime;
                    obj.CreatedBy = t.CreatedBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        //3. UPDATE
        public async Task<UserAttendanceLog> UpdateUserAttenList(UserAttendanceLog obj)
        {
            var Details = await _context.UserAttendanceLogs.FirstOrDefaultAsync(x => x.Id == obj.Id);
            if (Details != null)
            {
                if (Details.AttenTime != obj.AttenTime && Details.AttenTime != null)
                {
                    obj.updatedAttenTime = Details.AttenTime == obj.AttenTime ? Details.AttenTime : obj.AttenTime;
                    obj.updatedAttenDate = Details.AttenDate == obj.AttenDate ? Details.AttenDate : obj.AttenDate;
                    obj.AttenTime = Details.AttenTime;
                    obj.AttenDate = Details.AttenDate;
                }
                obj.ModifyOn = DateTime.Now;
                obj.Action = "Updated";
                _context.ChangeTracker.Clear();
                //_context.Entry<RolesMaster>(roleMaster).State = EntityState.Modified;
                _context.UserAttendanceLogs.Update(obj);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return obj;
        }

        //4. DELETE
        public async Task<UserAttendanceLog> DeleteUserAttenList(int id, string deletedByUserId)
        {
            UserAttendanceLog Details = new UserAttendanceLog();
            var Data = await _context.UserAttendanceLogs.FirstOrDefaultAsync(x => x.Id == id);
            if (Data != null)
            {
                Data.IsDeleted = 1;
                Data.DeletedBy = deletedByUserId;
                Data.DeletedOn = DateTime.Now;
                Data.Action = "Deleted";
                _context.ChangeTracker.Clear();
                _context.UserAttendanceLogs.Update(Data);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new NullReferenceException();
            }
            return Details;
        }

        //5. DETAILS
        public async Task<UserAttendanceLog> GetUserAttenListDetailsById(int id)
        {
            var query = (
             from t1 in _context.UserMasters
             join t2 in _context.UserAttendanceLogs
             on t1.Id equals t2.UserId
             where t2.CreatedBy == t1.Id.ToString()
             && t2.IsDeleted == 0
             && t2.Id == id
             select new
             {
                 Id = t2.Id,
                 UserId = t2.UserId,
                 UserName = t1.Name,
                 AttenDate = t2.AttenDate,
                 AttenTime = t2.AttenTime,
                 CreatedBy = t2.CreatedBy,
                 CreatedByUserName = t1.Name,
             }).ToList();

            UserAttendanceLog obj = new UserAttendanceLog();
            if (query != null)
            {
                foreach (var t in query)
                {
                    obj.Id = t.Id;
                    obj.UserId = t.UserId;
                    obj.UserName = t.UserName;
                    obj.AttenDate = t.AttenDate;
                    obj.AttenTime = t.AttenTime;
                    obj.CreatedBy = t.CreatedBy;
                    obj.CreatedByUserName = t.CreatedByUserName;
                }
                return obj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        // View User InOut Date and Time
        public async Task<List<AttendanceInOutLog>> GetAllUserInOutAttenList()
        {
            var query = await (
                        from t1 in _context.UserMasters
                        join t2 in _context.AttendanceInOutLogs
                        on t1.Id equals t2.UserId
                        join t3 in _context.ShiftReferMasters
                        on t2.SiftRefId equals t3.Id
                        select new
                        {
                            Id = t2.Id,
                            UserId = t2.UserId,
                            SiftRefId = t2.SiftRefId,
                            UserName = t1.Name,
                            ShiftName = t3.ShiftName,
                            AttenDate = t2.AttenDate,
                            AttenTime = t2.AttenTime,
                            InOut = t2.InOut
                        }).ToListAsync();

            List<AttendanceInOutLog> ListObj = new List<AttendanceInOutLog>();
            if (query != null)
            {
                foreach (var t in query)
                {
                    AttendanceInOutLog obj = new AttendanceInOutLog();
                    obj.Id = t.Id;
                    obj.UserId = t.UserId;
                    obj.SiftRefId = t.SiftRefId;
                    obj.UserName = t.UserName;
                    obj.ShiftName = t.ShiftName;
                    obj.AttenDate = t.AttenDate;
                    obj.AttenTime = t.AttenTime;
                    obj.InOut = t.InOut;
                    ListObj.Add(obj);
                }
                return ListObj;
            }
            else
            {
                throw new NullReferenceException();
            }
        }

        // View User Working Hours
        public async Task<List<UserWorkingHour>> GetAllUserWorkinghrAttenList()
        {
            List<UserWorkingHour> ListObj = new List<UserWorkingHour>();
            try
            {
                var query = await (
                         from t1 in _context.UserMasters
                         join t2 in _context.UserWorkingHours
                         on t1.Id equals t2.UserId
                         join t3 in _context.ShiftReferMasters
                         on t2.SiftRefId equals t3.Id
                         select new
                         {
                             Id = t2.Id,
                             UserId = t2.UserId,
                             SiftRefId = t2.SiftRefId,
                             UserName = t1.Name,
                             ShiftName = t3.ShiftName,
                             AttenDate = t2.AttenDate,
                             //AttenRemark = t2.AttenRemark,
                             WorkingHours = t2.WorkingHours.ToString(),
                             TotalHoursWorked = t2.TotalHoursWorked
                             //TotalBreakHours = t2.TotalBreakHours,
                         }).ToListAsync();
                if (query != null)
                {
                    foreach (var t in query)
                    {
                        UserWorkingHour obj = new UserWorkingHour();
                        obj.Id = t.Id;
                        obj.UserId = t.UserId;
                        obj.SiftRefId = t.SiftRefId;
                        obj.UserName = t.UserName;
                        obj.ShiftName = t.ShiftName;
                        obj.AttenDate = t.AttenDate;
                        //obj.AttenRemark = t.AttenRemark;
                        obj.TotalHoursWorked = t.TotalHoursWorked;
                        //obj.TotalBreakHours = t.TotalBreakHours;
                        obj.WorkingHours = TimeOnly.Parse(t.WorkingHours);
                        ListObj.Add(obj);
                    }
                }
                else
                {
                    throw new NullReferenceException();
                }
            }
            catch (Exception ex)
            {
                var message = ex.Message;
            }
            return ListObj;

        }
    }
}
