using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class RolesMaster
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    public string? ModifyBy { get; set; }

    public virtual ICollection<RoleControllActionMapping> RoleControllActionMappings { get; set; } = new List<RoleControllActionMapping>();

    public virtual ICollection<UserAttendanceLog> UserAttendanceLogCreatedByNavigations { get; set; } = new List<UserAttendanceLog>();

    public virtual ICollection<UserAttendanceLog> UserAttendanceLogDeletedByNavigations { get; set; } = new List<UserAttendanceLog>();

    public virtual ICollection<UserAttendanceLog> UserAttendanceLogModifyByNavigations { get; set; } = new List<UserAttendanceLog>();

    public virtual ICollection<UserRoleMapping> UserRoleMappings { get; set; } = new List<UserRoleMapping>();
}
