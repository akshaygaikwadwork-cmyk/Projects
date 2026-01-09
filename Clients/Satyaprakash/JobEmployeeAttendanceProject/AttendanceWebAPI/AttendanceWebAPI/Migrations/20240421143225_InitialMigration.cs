using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ControllerActionMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControllerName = table.Column<string>(type: "varchar(100)", nullable: true),
                    ActionMethodName = table.Column<string>(type: "varchar(100)", nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    ModifyOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "varchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ControllerActionMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RolesMasters",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "varchar(100)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    ModifyOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "varchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesMasters", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "ShiftReferMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShiftName = table.Column<string>(type: "varchar(20)", nullable: true),
                    ShiftDescription = table.Column<string>(type: "varchar(500)", nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShiftReferMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(100)", nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", nullable: false),
                    Address = table.Column<string>(type: "varchar(500)", nullable: true),
                    Phone = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    ModifyOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    Password = table.Column<string>(type: "varchar(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserMasters", x => x.Id);
                    table.UniqueConstraint("UQ__UserMast__5C7E359E41413842", x => x.Phone);
                    table.UniqueConstraint("UQ__UserMast__A9D10534D21267C8", x => x.Email);
                });

            migrationBuilder.CreateTable(
                name: "RoleControllActionMappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: true),
                    ContrActionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleControllActionMappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleControllActionMappings_ControllerActionMasters_ContrActionId",
                        column: x => x.ContrActionId,
                        principalTable: "ControllerActionMasters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RoleControllActionMappings_RolesMasters_RoleId",
                        column: x => x.RoleId,
                        principalTable: "RolesMasters",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Shifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartsFrom = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndsAt = table.Column<TimeOnly>(type: "time", nullable: true),
                    ShiftsReferenceId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shifts_ShiftReferMasters_ShiftsReferenceId",
                        column: x => x.ShiftsReferenceId,
                        principalTable: "ShiftReferMasters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AttendanceInOutLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    SiftRefId = table.Column<int>(type: "int", nullable: true),
                    AttenDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AttenTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    InOut = table.Column<string>(type: "varchar(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceInOutLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceInOutLogs_ShiftReferMasters_SiftRefId",
                        column: x => x.SiftRefId,
                        principalTable: "ShiftReferMasters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttendanceInOutLogs_UserMasters_UserId",
                        column: x => x.UserId,
                        principalTable: "UserMasters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserAttendanceLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    AttenDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AttenTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    updatedAttenDate = table.Column<DateOnly>(type: "date", nullable: true),
                    updatedAttenTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    IsDeleted = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    ModifyOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "varchar(100)", nullable: true),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Action = table.Column<string>(type: "varchar(100)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAttendanceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAttendanceLogs_UserMasters_UserId",
                        column: x => x.UserId,
                        principalTable: "UserMasters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoleMappings",
                columns: table => new
                {
                    Urmid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoleMappings", x => x.Urmid);
                    table.ForeignKey(
                        name: "FK_UserRoleMappings_RolesMasters_RoleId",
                        column: x => x.RoleId,
                        principalTable: "RolesMasters",
                        principalColumn: "RoleId");
                    table.ForeignKey(
                        name: "FK_UserRoleMappings_UserMasters_UserId",
                        column: x => x.UserId,
                        principalTable: "UserMasters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserWorkingHours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    SiftRefId = table.Column<int>(type: "int", nullable: true),
                    AttenDate = table.Column<DateOnly>(type: "date", nullable: true),
                    //AttenRemark = table.Column<string>(type: "varchar(20)", nullable: true),
                    WorkingHours = table.Column<TimeOnly>(type: "time", nullable: true),
                    TotalHoursWorked = table.Column<TimeOnly>(type: "time", nullable: true),
                    //TotalBreakHours = table.Column<TimeOnly>(type: "time)", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserWorkingHours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserWorkingHours_UserMasters_UserId",
                        column: x => x.UserId,
                        principalTable: "UserMasters",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceInOutLogs_SiftRefId",
                table: "AttendanceInOutLogs",
                column: "SiftRefId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceInOutLogs_UserId",
                table: "AttendanceInOutLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleControllActionMappings_ContrActionId",
                table: "RoleControllActionMappings",
                column: "ContrActionId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleControllActionMappings_RoleId",
                table: "RoleControllActionMappings",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_ShiftsReferenceId",
                table: "Shifts",
                column: "ShiftsReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAttendanceLogs_UserId",
                table: "UserAttendanceLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleMappings_RoleId",
                table: "UserRoleMappings",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoleMappings_UserId",
                table: "UserRoleMappings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserWorkingHours_UserId",
                table: "UserWorkingHours",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttendanceInOutLogs");

            migrationBuilder.DropTable(
                name: "RoleControllActionMappings");

            migrationBuilder.DropTable(
                name: "Shifts");

            migrationBuilder.DropTable(
                name: "UserAttendanceLogs");

            migrationBuilder.DropTable(
                name: "UserRoleMappings");

            migrationBuilder.DropTable(
                name: "UserWorkingHours");

            migrationBuilder.DropTable(
                name: "ControllerActionMasters");

            migrationBuilder.DropTable(
                name: "ShiftReferMasters");

            migrationBuilder.DropTable(
                name: "RolesMasters");

            migrationBuilder.DropTable(
                name: "UserMasters");
        }
    }
}
