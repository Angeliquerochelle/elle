CREATE TABLE [dbo].[UserRoles]
(
	[User_Id] INT NOT NULL, 
    [Role_Id] INT NOT NULL, 
    CONSTRAINT [PK_ProductUnit] PRIMARY KEY CLUSTERED ([User_Id] ASC, [Role_Id] ASC),
    CONSTRAINT [FK_UserRoles_Users_User_Id] FOREIGN KEY ([User_Id]) REFERENCES [Users]([User_Id]), 
    CONSTRAINT [FK_UserRoles_Roles_Role_Id] FOREIGN KEY ([Role_Id]) REFERENCES [Roles]([Role_Id])
)
