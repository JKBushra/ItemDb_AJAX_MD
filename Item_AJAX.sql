Create Database ItemDB_Ajax
GO

use ItemDB_Ajax
go

Create Table Items
(
	ItemId Int IDENTITY PRIMARY KEY,
	ItemName NVARCHAR(50)NOT NULL
)
GO

CREATE TABLE Customers
(
	CustomerId INT IDENTITY PRIMARY KEY,
	CustomerName NVARCHAR(50) NOT NULL,
	BirthDate DATE NOT NULL,
	Age INT NOT NULL,
	Picture NVARCHAR(MAX) NULL,
	MaritalStatus BIT NULL
)

GO


Create Table OrderEntries
(
	OrderEntryId INT Identity Primary Key,
	CustomerId Int Not null References Customers(CustomerId),
	ItemId INT NOT NULL REFERENCES Items(ItemId)
)
go
Select * from Items
select * from Customers
Select * from OrderEntries