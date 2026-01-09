using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

public partial class UserAttendanceLog
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [ForeignKey("userMasterFK")]
    public int? UserId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? AttenDate { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? AttenTime { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? updatedAttenDate { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? updatedAttenTime { get; set; }

    [DefaultValue(0)]
    public int? IsDeleted { get; set; } = 0;

    [Column(TypeName = "varchar(100)")]
    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? ModifyBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? DeletedBy { get; set; }

    public DateTime? DeletedOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? Action { get; set; }

    public string? UserName { get; set; }

    public string? CreatedByUserName { get; set; }
    //public virtual UserMaster? userMasterFK { get; set; }
}
