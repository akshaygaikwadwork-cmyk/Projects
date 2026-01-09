using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AttendanceWebAPI.Models;

[Index(nameof(Email), nameof(Phone), IsUnique = true)]
public partial class UserMaster
{
    [Key]
    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public int Id { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string Name { get; set; } = null!;

    [Column(TypeName = "varchar(100)")]
    public string Email { get; set; } = null!;

    [Column(TypeName = "varchar(500)")]
    public string? Address { get; set; }

    [Column(TypeName = "bigint")]
    public long Phone { get; set; }

    [DefaultValue(1)]
    public int? IsActive { get; set; } = 1;

    public DateTime? CreatedOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? CreatedBy { get; set; }

    public DateTime? ModifyOn { get; set; }

    [Column(TypeName = "varchar(100)")]
    public string? ModifyBy { get; set; }

    [Column(TypeName = "varchar(MAX)")]
    public string? Password { get; set; }
    public string? CreatedByUserName { get; set; }
}
