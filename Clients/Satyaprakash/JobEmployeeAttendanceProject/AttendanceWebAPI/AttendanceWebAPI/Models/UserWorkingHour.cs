using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class UserWorkingHour
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [ForeignKey("userMasterFK")]
    public int? UserId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? AttenDate { get; set; }

    [Column(TypeName = "varchar(20)")]
    //public string? AttenRemark { get; set; }

    public TimeOnly? WorkingHours { get; set; }

    public TimeOnly? TotalHoursWorked { get; set; }

    //public TimeOnly? TotalBreakHours { get; set; }

    public int? SiftRefId { get; set; }

    [NotMapped]
    public string? UserName { get; set; }

    [NotMapped]
    public string? ShiftName { get; set; }

    //public virtual UserMaster? userMasterFK { get; set; }
}
