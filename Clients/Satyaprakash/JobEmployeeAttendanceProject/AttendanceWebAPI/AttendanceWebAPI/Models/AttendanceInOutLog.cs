using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class AttendanceInOutLog
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [ForeignKey("userMasterFK")]
    public int? UserId { get; set; }

    [ForeignKey("shiftRefMasterFK")]
    public int? SiftRefId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? AttenDate { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? AttenTime { get; set; }

    [Column(TypeName ="varchar(10)")]
    public string? InOut { get; set; }

    public string? UserName { get; set; }
    public string? ShiftName { get; set; }

    //public virtual UserMaster? userMasterFK { get; set; }
    //public virtual ShiftReferMaster? shiftRefMasterFK { get; set; }

}
