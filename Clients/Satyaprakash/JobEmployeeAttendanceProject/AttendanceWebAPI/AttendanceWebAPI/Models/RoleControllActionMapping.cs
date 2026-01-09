using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class RoleControllActionMapping
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [ForeignKey("roleMasterFK")]
    public int? RoleId { get; set; }

    [ForeignKey("ContrActioMasterFK")]
    public int? ContrActionId { get; set; }

    public string? RoleName { get; set; }

    public string? ControllerActionName { get; set; }

    //public virtual RolesMaster? roleMasterFK { get; set; }
    //public virtual ControllerActionMaster? ContrActioMasterFK { get; set; }
}
