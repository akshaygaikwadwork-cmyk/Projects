using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class ShiftReferMaster
{
    public int Id { get; set; }

    public string? ShiftName { get; set; }

    public string? ShiftDescription { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<AttendanceInOutLog> AttendanceInOutLogs { get; set; } = new List<AttendanceInOutLog>();

    public virtual ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
