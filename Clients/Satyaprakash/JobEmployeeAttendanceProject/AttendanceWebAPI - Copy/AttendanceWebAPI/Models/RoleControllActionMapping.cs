using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class RoleControllActionMapping
{
    public int Id { get; set; }

    public int? RoleId { get; set; }

    public int? ContrActionId { get; set; }

    public virtual ControllerActionMaster? ContrAction { get; set; }

    public virtual RolesMaster? Role { get; set; }
}
