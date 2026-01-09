using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace AttendanceWebAPI.Models;

public partial class UserMaster
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Address { get; set; }

    public long Phone { get; set; }

    [DefaultValue(true)]
    public bool? IsActive { get; set; }

    //public DateTime? CreatedOn { get; set; }

    //public string? CreatedBy { get; set; }

    //public DateTime? ModifyOn { get; set; }

    //public string? ModifyBy { get; set; }

    public string? Password { get; set; }

    //public virtual ICollection<AttendanceInOutLog> AttendanceInOutLogs { get; set; } = new List<AttendanceInOutLog>();

    //public virtual ICollection<UserAttendanceLog> UserAttendanceLogs { get; set; } = new List<UserAttendanceLog>();

    //public virtual ICollection<UserRoleMapping> UserRoleMappings { get; set; } = new List<UserRoleMapping>();

    //public virtual ICollection<UserWorkingHour> UserWorkingHours { get; set; } = new List<UserWorkingHour>();
}
