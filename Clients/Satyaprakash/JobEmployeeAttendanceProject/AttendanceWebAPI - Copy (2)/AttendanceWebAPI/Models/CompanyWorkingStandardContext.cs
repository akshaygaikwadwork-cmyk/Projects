using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AttendanceWebAPI.Models;

public partial class CompanyWorkingStandardContext : DbContext
{
    public CompanyWorkingStandardContext()
    {
    }

    public CompanyWorkingStandardContext(DbContextOptions<CompanyWorkingStandardContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AttendanceInOutLog> AttendanceInOutLogs { get; set; }

    public virtual DbSet<ControllerActionMaster> ControllerActionMasters { get; set; }

    public virtual DbSet<RoleControllActionMapping> RoleControllActionMappings { get; set; }

    public virtual DbSet<RolesMaster> RolesMasters { get; set; }

    public virtual DbSet<Shift> Shifts { get; set; }

    public virtual DbSet<ShiftReferMaster> ShiftReferMasters { get; set; }

    public virtual DbSet<UserAttendanceLog> UserAttendanceLogs { get; set; }

    public virtual DbSet<UserMaster> UserMasters { get; set; }

    public virtual DbSet<UserRoleMapping> UserRoleMappings { get; set; }

    public virtual DbSet<UserWorkingHour> UserWorkingHours { get; set; }

}
