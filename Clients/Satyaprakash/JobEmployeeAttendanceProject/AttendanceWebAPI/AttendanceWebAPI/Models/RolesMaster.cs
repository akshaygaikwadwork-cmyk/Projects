using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class RolesMaster
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int RoleId { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string RoleName { get; set; } = null!;

    [DefaultValue(1)]
    public int? IsActive { get; set; } = 1;

    public DateTime? CreatedOn { get; set; } = DateTime.Now;

    [Column(TypeName = "varchar(100)")]
    public string? CreatedBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? ModifyBy { get; set; }
    public string? CreatedByUserName { get; set; }
}
