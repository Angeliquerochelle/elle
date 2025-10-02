CREATE TABLE [dbo].[Users]
(
	[User_Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [UserName] VARCHAR(100) NULL, 
    [FirstName] VARCHAR(50) NULL, 
    [LastName] VARCHAR(50) NULL,
    [Email] VARCHAR(150) NULL, 
    [Password] VARCHAR(100) NULL 
    
)
