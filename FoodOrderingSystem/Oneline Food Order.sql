create database [Online Food Order]

use [Online Food Order]

--Product Master--
------------------------
create table Product_mast(Pid int primary key not null,PName nvarchar(50),Details nvarchar(50)null,Price float null,
Image nvarchar(500)null,Cname nvarchar(50)null,Status int null default(0),EDate datetime null)

---Product_mast AutogenerateNo--
---------------------------------------
create procedure Product_mastAutono
as
begin
declare @Pid int,@maxno varchar(20);

set @Pid=(select MAX(Pid)from Product_mast);
set @maxno=isnull(@Pid,0)+1;
select @maxno 
end

--Insert Procedure--
----------------------------
alter procedure Product_Insert(@Pid int,@PName nvarchar(50),@Details nvarchar(50),@Price float,@Image nvarchar(500),
@Cname nvarchar(50))
as
begin
insert into Product_mast(Pid,PName,Details,Price,Image,Cname,EDate)values(@Pid,@PName,@Details,@Price,@Image,@Cname,GETDATE())
end
go

--display procedure--
---------------------------
create procedure product_display
as
select * from Product_mast

--delete--
---------------
create procedure product_Delete @Pid int
as
delete from Product_mast where Pid=@Pid

--search--
---------------
create procedure product_search @Pid int
as
select * from Product_mast where Pid=@Pid

-Cfood display--
-----------------------
create proc CFood_disp @Cname nvarchar(50)
as
select * from Product_mast where Cname=@Cname

--User Master--
-----------------------
create table User_Mast(UID int primary key not null,Fname nvarchar(50) null,Lname nvarchar(50)null,Mobile nvarchar(50)null,Gender nvarchar(50)null,Address nvarchar(50)null,
City nvarchar(50)null,Pincode nvarchar(50)null,Email nvarchar(50)null,Password nvarchar(50)null,Edate datetime null)

---User_Mast AutogenerateNo--
---------------------------------------
create procedure User_MastAutono
as
begin
declare @UID int,@maxno varchar(20);

set @UID=(select MAX(UID)from User_Mast);
set @maxno=isnull(@UID,0)+1;
select @maxno 
end

--insert--
---------------
create procedure User_Insert(@UID int,@Fname nvarchar(50),@Lname nvarchar(50),
@Mobile nvarchar(50),@Gender nvarchar(50),@Address nvarchar(50),@City nvarchar(50),
@Pincode nvarchar(50),@Email nvarchar(50),@Password nvarchar(50))
as
begin
insert into User_Mast(UID,Fname,Lname,Mobile,Gender,Address,City,Pincode,Email,Password,Edate)values(@UID,@Fname,@Lname,
@Mobile,@Gender,@Address,@City,@Pincode,@Email,@Password,getdate())
end
go
--search E_mail--
-----------------------
create procedure User_Email @Email nvarchar(50)
as
begin
select Email from User_Mast where Email=@Email
end
go

--Login--
---------------
create proc User_Login  @Email nvarchar(50)
as
begin
select * from User_Mast where Email=@Email
end
go

--display users--
-----------------
create proc User_Display 
as
begin
select * from User_Mast
end
go

--display through users_Id--
----------------------------------
create proc User_Display2 @UID int
as
begin
select * from User_Mast where UID=@UID
end
go

--change password--
-------------------------------
create procedure User_Changepassword @UID int,@Password nvarchar(50)
as
begin
update User_Mast set Password=@Password where UID=@UID
end
go

--Order Table--
----------------------
create table Order_Mast(Oid int primary key,Email nvarchar(50)null,PName nvarchar(50)null,
Price float null,Qnt int null,TotalPrice float null,Image nvarchar(500)null,Status int null,Edate datetime)

select * from Order_Mast
--insert procedure--
------------------------------
create procedure Order_MastInsert(@Oid int,@Email nvarchar(50),@PName nvarchar(50),@Price float,
@Qnt int,@TotalPrice float,@Image nvarchar(500),@Status int)
as
begin
insert into Order_Mast(Oid,Email,PName,Price,Qnt,TotalPrice,Image,Status,Edate)values(@Oid,@Email,@PName,@Price,
@Qnt,@TotalPrice,@Image,@Status,GETDATE())
end
go

--Display--
--------------------
alter proc Order_Mast_Disp @Email nvarchar(50),@Status int
as
begin
select * from Order_Mast where Email=@Email and Status=@Status
end
go

---search--
------------------
create procedure SeacrchEmail_PName @Email nvarchar(50),@PName nvarchar(50)
as
begin
select * from Order_Mast where Email=@Email and PName=@PName
end
go

--update Quntity,TotalPrice through Oid--
--------------------------------------------
create procedure Update_Order_Mast @Oid int,@Qnt int,@TotalPrice float
as
begin
update Order_Mast set Qnt=Qnt+@Qnt,TotalPrice=TotalPrice+@TotalPrice where Oid=@Oid
end
go

--delete--
------------
create procedure Delete_Order_Mast @Oid int
as
begin
delete from Order_Mast where Oid=@Oid
end
go

--Display through Email_Id--
----------------------------------
create procedure  Order_Mast_Email @Email nvarchar(50)
as
begin
select * from Order_Mast where Email=@Email
end
go

--searching through Status--
----------------------------------
create procedure Order_Mast_searching_through_status @Status int
as
begin
select * from Order_Mast where Status=@Status
end
go

--update status--
-------------------------
alter procedure Order_Mast_update @Status int,@Oid int
as
begin
update Order_Mast set Status=Status+@Status where Oid=@Oid
end
go

--searching Emailid--
-------------------------------
create procedure Order_Mast_searching_Emailid 
as
begin
select distinct Email from Order_Mast
end
go

---Order_Mast AutogenerateNo--
---------------------------------------
create procedure Order_MastAutono
as
begin
declare @Oid int,@maxno varchar(20);

set @Oid=(select MAX(Oid)from Order_Mast);
set @maxno=isnull(@Oid,0)+1;
select @maxno 
end

--Total Amount-
-----------------------
create proc Total_Amount @Email nvarchar(50)
as
begin
select sum(TotalPrice) from Order_Mast where Email=@Email
end
go

--Update Status--
----------------------------
create proc Order_Mast_Update_Status @Email nvarchar(50),@Status int
as
begin
update Order_Mast set Status=@Status where Email=@Email
end
go

--Payment Master--
--------------------------
CREATE TABLE Payment_Mast
(
	[PID] [int]primary key NOT NULL,
	[Email] [nvarchar](50) NULL,
	[Type] [nvarchar](50) NULL,
	[BankName] [nvarchar](50) NULL,
	[CardNo] [nvarchar](50) NULL,
	[CCV] [int] NULL,
	[Amount] [float] NULL,
	[Edate] [datetime] NULL,
)


--Insert Procedure--
----------------------
create procedure Payment_Mast_Insert @PID int,@Email nvarchar(50),@Type nvarchar(50),@BankName nvarchar(50),
@CardNo nvarchar(50),@CCV int,@Amount float
as
begin
insert into  Payment_Mast(PID,Email,Type,BankName,CardNo,CCV,Amount,Edate)values(@PID,@Email,@Type,@BankName,@CardNo,
@CCV,@Amount,GETDATE())
end
go



---Payment_Mast AutogenerateNo--
---------------------------------------
create procedure Payment_MastAutono
as
begin
declare @PID int,@maxno varchar(20);

set @PID=(select MAX(PID)from Payment_Mast);
set @maxno=isnull(@PID,0)+1;
select @maxno 
end

--display email in payment master--
------------------------------------------
create proc Payment_Mast_display_email
as
begin
select distinct Email from Payment_Mast
end
go

--display through email_id in payment master--
----------------------------------------------
alter proc Payment_Mast_display_through_email @Email nvarchar(50)
as
begin
select * from Payment_Mast where Email=@Email
end
go