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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //UserRoleMapping
        modelBuilder.Entity<UserRoleMapping>().Ignore(c => c.UserName);
        modelBuilder.Entity<UserRoleMapping>().Ignore(c => c.RoleName);

        //UserAttendanceLog
        modelBuilder.Entity<UserAttendanceLog>().Ignore(c => c.UserName);
        modelBuilder.Entity<UserAttendanceLog>().Ignore(c => c.CreatedByUserName);

        //UserWorkingHour
        modelBuilder.Entity<UserWorkingHour>().Ignore(c => c.UserName);
        modelBuilder.Entity<UserWorkingHour>().Ignore(c => c.ShiftName);

        //AttendanceInOutLog
        modelBuilder.Entity<AttendanceInOutLog>().Ignore(c => c.UserName);
        modelBuilder.Entity<AttendanceInOutLog>().Ignore(c => c.ShiftName);

        //RoleControllActionMapping
        modelBuilder.Entity<RoleControllActionMapping>().Ignore(c => c.RoleName);
        modelBuilder.Entity<RoleControllActionMapping>().Ignore(c => c.ControllerActionName);

        //UserMaster
        modelBuilder.Entity<UserMaster>().Ignore(c => c.CreatedByUserName);

        //RolesMaster
        modelBuilder.Entity<RolesMaster>().Ignore(c => c.CreatedByUserName);

        //ControllerActionMaster
        modelBuilder.Entity<ControllerActionMaster>().Ignore(c => c.CreatedByUserName);

    }

}
