Create Database ItemDB_Ajax
GO
Use ItemDB_Ajax
GO

Create Table Items
(
	ItemId Int IDENTITY PRIMARY KEY,
	ItemName NVARCHAR(50)NOT NULL
)
GO

CREATE TABLE Customers
(
	CustomerId INT IDENTITY PRIMARY KEY,
	CustomertName NVARCHAR(50) NOT NULL,
	BirthDate DATE NOT NULL,
	Age INT NOT NULL,
	Picture NVARCHAR(MAX) NULL,
	MaritalStatus BIT NULL
)

GO

Create Table OrderEntries
(
	OrderEntryId INT Identity Primary Key,
	CustomerId Int Not null References Customers(CustomerID),
	ItemId INT NOT NULL REFERENCES Items(ItemId)
)
go
Select * from Items
select * from Customers
Select * from OrderEntries