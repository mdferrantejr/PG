Create Table Contacts (
Id int Primary Key Identity(1,1),
FirstName varchar(100) not null,
LastName varchar(250) not null,
Phone varchar(25) not null,
Email varchar(250) not null,
AlternatePHone varchar(25)
)

Create Index IX_Contacts_First_Last ON Contacts (FirstName, LastName)