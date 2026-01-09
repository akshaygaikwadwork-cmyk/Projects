using System;
using System.Collections.Generic;

namespace AttendanceWebAPI.Models;

public partial class ControllerActionMaster
{
    public int Id { get; set; }

    public string? ControllerName { get; set; }

    public string? ActionMethodName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    public string? ModifyBy { get; set; }

    public virtual ICollection<RoleControllActionMapping> RoleControllActionMappings { get; set; } = new List<RoleControllActionMapping>();
}
