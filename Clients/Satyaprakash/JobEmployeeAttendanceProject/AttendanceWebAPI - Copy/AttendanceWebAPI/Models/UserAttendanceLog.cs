using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class UserAttendanceLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateOnly? AttenDate { get; set; }

    public TimeOnly? AttenTime { get; set; }

    public bool? IsDeleted { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? ModifyBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    public int? DeletedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    public string? Action { get; set; }

    public virtual RolesMaster? CreatedByNavigation { get; set; }

    public virtual RolesMaster? DeletedByNavigation { get; set; }

    public virtual RolesMaster? ModifyByNavigation { get; set; }

    public virtual UserMaster? User { get; set; }
}
