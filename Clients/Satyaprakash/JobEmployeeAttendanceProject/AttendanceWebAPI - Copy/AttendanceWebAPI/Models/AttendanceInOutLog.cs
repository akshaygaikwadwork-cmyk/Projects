using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class AttendanceInOutLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? SiftRefId { get; set; }

    public DateOnly? AttenDate { get; set; }

    public TimeOnly? AttenTime { get; set; }

    public string? InOut { get; set; }

    public virtual ShiftReferMaster? SiftRef { get; set; }

    public virtual UserMaster? User { get; set; }
}
