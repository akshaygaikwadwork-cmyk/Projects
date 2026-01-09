using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class Shift
{
    public int Id { get; set; }

    public TimeOnly? StartsFrom { get; set; }

    public TimeOnly? EndsAt { get; set; }

    public int? ShiftsReferenceId { get; set; }

    public bool? IsActive { get; set; }

    public virtual ShiftReferMaster? ShiftsReference { get; set; }
}
