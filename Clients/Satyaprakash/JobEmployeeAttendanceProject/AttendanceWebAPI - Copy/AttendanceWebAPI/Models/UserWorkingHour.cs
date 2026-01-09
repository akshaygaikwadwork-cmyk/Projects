using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class UserWorkingHour
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public DateOnly? AttenDate { get; set; }

    public string? AttenRemark { get; set; }

    public short? WorkingHours { get; set; }

    public virtual UserMaster? User { get; set; }
}
