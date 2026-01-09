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

    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-I5LLE3S\\SQLEXPRESS; Initial Catalog=CompanyWorkingStandard; Integrated Security=True; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AttendanceInOutLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Attendan__3214EC07AB98A3F6");

            entity.ToTable("AttendanceInOutLog");

            entity.Property(e => e.InOut)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("In_Out");

            entity.HasOne(d => d.SiftRef).WithMany(p => p.AttendanceInOutLogs)
                .HasForeignKey(d => d.SiftRefId)
                .HasConstraintName("FK__Attendanc__SiftR__0D7A0286");

            //entity.HasOne(d => d.User).WithMany(p => p.AttendanceInOutLogs)
            //    .HasForeignKey(d => d.UserId)
            //    .HasConstraintName("FK__Attendanc__UserI__0C85DE4D");
        });

        modelBuilder.Entity<ControllerActionMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Controll__3214EC07E118DC83");

            entity.ToTable("ControllerActionMaster");

            entity.Property(e => e.ActionMethodName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ControllerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifyBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModifyOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<RoleControllActionMapping>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RoleCont__3214EC07D4F41C2D");

            entity.ToTable("RoleControllActionMapping");

            entity.HasOne(d => d.ContrAction).WithMany(p => p.RoleControllActionMappings)
                .HasForeignKey(d => d.ContrActionId)
                .HasConstraintName("FK__RoleContr__Contr__5812160E");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleControllActionMappings)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__RoleContr__RoleI__571DF1D5");
        });

        modelBuilder.Entity<RolesMaster>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__RolesMas__8AFACE1AAF77165B");

            entity.ToTable("RolesMaster");

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModifyBy)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModifyOn).HasColumnType("datetime");
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Shifts__3214EC077F7F84B7");

            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ShiftsReference).WithMany(p => p.Shifts)
                .HasForeignKey(d => d.ShiftsReferenceId)
                .HasConstraintName("FK__Shifts__ShiftsRe__619B8048");
        });

        modelBuilder.Entity<ShiftReferMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ShiftRef__3214EC070072A15F");

            entity.ToTable("ShiftReferMaster");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ShiftDescription)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ShiftName)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UserAttendanceLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserAtte__3214EC07244ACD4B");

            entity.ToTable("UserAttendanceLog");

            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeletedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.ModifyOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.UserAttendanceLogCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK__UserAtten__Creat__04E4BC85");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.UserAttendanceLogDeletedByNavigations)
                .HasForeignKey(d => d.DeletedBy)
                .HasConstraintName("FK__UserAtten__Delet__08B54D69");

            entity.HasOne(d => d.ModifyByNavigation).WithMany(p => p.UserAttendanceLogModifyByNavigations)
                .HasForeignKey(d => d.ModifyBy)
                .HasConstraintName("FK__UserAtten__Modif__06CD04F7");

            //entity.HasOne(d => d.User).WithMany(p => p.UserAttendanceLogs)
            //    .HasForeignKey(d => d.UserId)
            //    .HasConstraintName("FK__UserAtten__UserI__02FC7413");
        });

        modelBuilder.Entity<UserMaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserMast__3214EC077D088F02");

            entity.ToTable("UserMaster");

            entity.HasIndex(e => e.Phone, "UQ__UserMast__5C7E359EE25FA823").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__UserMast__A9D10534DAEB6E04").IsUnique();

            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            //entity.Property(e => e.CreatedBy)
            //    .HasMaxLength(100)
            //    .IsUnicode(false);
            //entity.Property(e => e.CreatedOn)
            //    .HasDefaultValueSql("(getdate())")
            //    .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            //entity.Property(e => e.ModifyBy)
            //    .HasMaxLength(100)
            //    .IsUnicode(false);
            //entity.Property(e => e.ModifyOn).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Password).IsUnicode(false);
        });

        modelBuilder.Entity<UserRoleMapping>(entity =>
        {
            entity.HasKey(e => e.Urmid).HasName("PK__UserRole__F474205676A92500");

            entity.ToTable("UserRoleMapping");

            entity.Property(e => e.Urmid).HasColumnName("URMId");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoleMappings)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__UserRoleM__RoleI__5BE2A6F2")
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserRoleM__UserI__5AEE82B9");
        });

        modelBuilder.Entity<UserWorkingHour>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserWork__3214EC07CF9CCEBA");

            entity.Property(e => e.AttenRemark)
                .HasMaxLength(20)
                .IsUnicode(false);

            //entity.HasOne(d => d.User).WithMany(p => p.UserWorkingHours)
            //    .HasForeignKey(d => d.UserId)
            //    .HasConstraintName("FK__UserWorki__UserI__10566F31");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
