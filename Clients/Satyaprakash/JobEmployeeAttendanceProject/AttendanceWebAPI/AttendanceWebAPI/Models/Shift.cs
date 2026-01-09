using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class Shift
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? StartsFrom { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? EndsAt { get; set; }

    [ForeignKey("shiftRefMasterFK")]
    public int? ShiftsReferenceId { get; set; }

    [DefaultValue(1)]
    public int? IsActive { get; set; } = 1;

    public string? ShiftName { get; set; }

    //public virtual ShiftReferMaster? shiftRefMasterFK { get; set; }
}
