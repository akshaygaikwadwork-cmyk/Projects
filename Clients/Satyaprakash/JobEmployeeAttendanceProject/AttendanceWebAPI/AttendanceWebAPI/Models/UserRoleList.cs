namespace AttendanceWebAPI.Models
{
    public class UserRoleList
    {
        public List<UserMaster>? userMasters {  get; set; }

        public List<RolesMaster>? rolesMaster { get; set; }
    }
}
