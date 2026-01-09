--DATABASE -
--CREATE DATABASE CompanyWorkingStandard

--Use CompanyWorkingStandard

--TABLE USER -
CREATE TABLE UserMaster
(
Id int primary key identity(1,1) not null,
[Name] varchar(100) not null,
Email varchar(100) not null unique,
[Password] varchar(max),
[Address] varchar(500) null,
Phone BigInt unique not null,
IsActive bit default 1, --1 User is active and 0 User is not active
CreatedOn datetime default getdate(),
CreatedBy varchar(100),
ModifyOn datetime,
ModifyBy varchar(100),
)

--TABLE ROLES -
CREATE TABLE RolesMaster
(
RoleId int primary key identity(1,1) not null,
RoleName varchar(100) not null,
IsActive bit default 1, --1 Role is active and 0 Role is not active
CreatedOn datetime default getdate(),
CreatedBy varchar(100),
ModifyOn datetime,
ModifyBy varchar(100)
)

--TABLE ControllerAction -
CREATE TABLE ControllerActionMaster
(
Id int primary key identity(1,1) not null,
ControllerName varchar(100),
ActionMethodName varchar(100),
IsActive bit default 1, --1 Role is active and 0 Role is not active
CreatedOn datetime default getdate(),
CreatedBy varchar(100),
ModifyOn datetime,
ModifyBy varchar(100)
)

--TABLE RoleControlActiMap -
CREATE TABLE RoleControllActionMapping
(
Id int primary key identity(1,1) not null,
RoleId int Foreign key references RolesMaster(RoleId),
ContrActionId int Foreign key references ControllerActionMaster(Id),
)

--TABLE UserRoleMapping -
CREATE TABLE UserRoleMapping
(
URMId int primary key identity(1,1) not null,
UserId int Foreign key references UserMaster(Id), 
RoleId int Foreign key references RolesMaster(RoleId),
)

--TABLE ShiftReferences
CREATE TABLE ShiftReferMasters
(
Id int primary key identity(1,1) not null,
ShiftName varchar(20),
ShiftDescription varchar(500),
IsActive int default 1 --1 Shift is active and 0 Shift is not active
)

--TABLE Shifts
CREATE TABLE Shifts
(
Id int primary key identity(1,1) not null,
StartsFrom time,
EndsAt time,
ShiftsReferenceId int foreign key references ShiftReferMasters(Id),
IsActive int default 1 --1 Shift is active and 0 Shift is not active
)

----TABLE Attendance
--CREATE TABLE Attendance
--(
--Id int primary key identity(1,1) not null,
--UserId int foreign key references UserMaster(Id),
--ShiftId int foreign key references Shifts(Id),
--AttenDate Date,
--InTime Time,
--OutTime Time,
--WorkingHours int,
--IsDeleted bit default 0, --0 false, 1 true
--CreatedBy varchar(100),
--CreatedOn Datetime,
--ModifyBy varchar(100),
--ModifyOn Datetime,
--DeletedBy varchar(100),
--DeletedOn Datetime,
--Action varchar(20) -- Inserted,Updated,Deleted
--)

--TABLE UserAttendanceLog
CREATE TABLE UserAttendanceLog
(
Id int primary key identity(1,1) not null,
UserId int foreign key references UserMaster(Id),
AttenDate Date,
AttenTime Time,
IsDeleted bit default 0, --0 false, 1 true
CreatedBy varchar(100),
CreatedOn Datetime,
ModifyBy varchar(100),
ModifyOn Datetime,
DeletedBy varchar(100),
DeletedOn Datetime,
Action varchar(20) -- Inserted,Updated,Deleted
)
--TABLE AttendanceInOutLog
CREATE TABLE AttendanceInOutLogs
(
Id int primary key identity(1,1) not null,
UserId int foreign key references UserMasters(Id),
SiftRefId int foreign key references ShiftReferMasters(Id),
AttenDate Date,
AttenTime Time,
InOut varchar(10)
)

--TABLE UserWorkingHours
CREATE TABLE UserWorkingHours
(
Id int primary key identity(1,1) not null,
UserId int foreign key references UserMaster(Id),
AttenDate Date,
AttenRemark Varchar(50),--HalfDay, FullDay
WorkingHours time,
TotalHoursWorked TIME,
TotalBreakHours TIME
)

--TABLE Job_codeMaster
CREATE TABLE Job_codeMaster
(
	JobId int primary key identity(1,1),
	JobCode varchar(100),
	JobDescription varchar(300),
	DB_Name varchar(100),
	SP_Name varchar(200),
	syncStartDate datetime,
	syncEndDate datetime
)

--------------------------------------------------------------Master Data Entry------------------------------------------------------------

--User Master Data Entry


--Role Master Data Entry

--INSERT [dbo].[RolesMaster] ([RoleId], [RoleName], [IsActive], [CreatedOn], [CreatedBy], [ModifyOn], [ModifyBy]) VALUES (1, N'Super Admin', 1, CAST(N'2024-04-13T18:24:05.847' AS DateTime), N'AK', NULL, NULL)
--INSERT [dbo].[RolesMaster] ([RoleId], [RoleName], [IsActive], [CreatedOn], [CreatedBy], [ModifyOn], [ModifyBy]) VALUES (2, N'Admin', 1, CAST(N'2024-04-13T18:24:28.180' AS DateTime), N'AK', NULL, NULL)
--INSERT [dbo].[RolesMaster] ([RoleId], [RoleName], [IsActive], [CreatedOn], [CreatedBy], [ModifyOn], [ModifyBy]) VALUES (3, N'Power User', 1, CAST(N'2024-04-13T18:24:40.563' AS DateTime), N'AK', NULL, NULL)
--INSERT [dbo].[RolesMaster] ([RoleId], [RoleName], [IsActive], [CreatedOn], [CreatedBy], [ModifyOn], [ModifyBy]) VALUES (4, N'User', 1, CAST(N'2024-04-13T18:24:48.250' AS DateTime), N'AK', NULL, NULL)

--Controller Master Data Entry

select * from UserMaster

select * from RolesMaster

select * from UserRoleMapping

