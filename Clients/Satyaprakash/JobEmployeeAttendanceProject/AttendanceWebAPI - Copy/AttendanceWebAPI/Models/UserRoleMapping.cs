using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class UserRoleMapping
{
    public int? Urmid { get; set; }

    public int? UserId { get; set; }

    public int? RoleId { get; set; }

    public virtual RolesMaster? Role { get; set; }

    public virtual UserMaster? User { get; set; }
}
