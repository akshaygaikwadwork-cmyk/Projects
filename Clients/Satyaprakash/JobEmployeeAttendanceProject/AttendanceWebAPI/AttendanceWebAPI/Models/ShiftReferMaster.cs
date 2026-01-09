using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class ShiftReferMaster
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [Column(TypeName = "varchar(20)")]
    public string? ShiftName { get; set; }

    [Column(TypeName = "varchar(500)")]
    public string? ShiftDescription { get; set; }

    [DefaultValue(1)]
    public int? IsActive { get; set; } = 1;
}
