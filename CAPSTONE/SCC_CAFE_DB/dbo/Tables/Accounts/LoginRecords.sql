CREATE TABLE [dbo].[LoginRecords]
(
	[Log_Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [Role] VARCHAR(50) NULL,
    [FirstName] VARCHAR(50) NULL, 
    [LastName] VARCHAR(50) NULL, 
    [UserName] VARCHAR(50) NULL, 
    [Email] VARCHAR(100) NULL, 
    [Date] DATETIME NULL 
)
