Create Procedure AddContact @FirstName varchar(100), @LastName varchar(250), @Email varchar(250), @Phone varchar(25), @AlternatePhone varchar(25) null
AS

Insert into Contacts (FirstName, LastName, Email, Phone, AlternatePhone)
values
(@FirstName, @LastName, @Email, @Phone, @AlternatePhone)