create table tbl_mstUser 
(
id int primary key identity(1,1),
username varchar(255),
password varchar(255),
updated_at datetime,
created_at datetime,
email varchar(255) unique not null,
mobile varchar(50) unique not null,
is_active int default 1
)

create table tbl_login
(
id int primary key identity(1,1),
email varchar(100),
password varchar(100),
login_at datetime,
log_out datetime
)

create table tbl_currency
(
id int primary key identity(1,1),
title varchar(255) not null,
currency varchar(5) not null,
updated_at datetime,
created_at datetime,
is_active int default 1
)

create table tbl_category
(
id int primary key identity(1,1),
currency_id int,
title varchar(255) not null,
category_image varchar(500),
updated_at datetime,
created_at datetime,
is_active int default 1
)

create table tbl_ExpensesTransaction
(
id int primary key identity(1,1),
currency_id int not null,
category_id int not null,
amount decimal(18,2) not null,
comment varchar(500),
updated_at datetime,
created_at datetime,
is_active int default 1
)

create table tbl_Exception_log
(
id int primary key identity(1,1),
error_code int,
error_message varchar(max),
created_at datetime default getdate()
)
