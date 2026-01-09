using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class UserRoleMapping
{
    [Key]
    public int Urmid { get; set; }

    [ForeignKey("userMasterFK")]
    public int? UserId { get; set; }

    [ForeignKey("roleMasterFK")]
    public int? RoleId { get; set; }

    public string? UserName { get; set; }
    public string? RoleName { get; set; }
    //public virtual UserMaster? userMasterFK { get; set; }
    //public virtual RolesMaster? roleMasterFK { get; set; }
}
