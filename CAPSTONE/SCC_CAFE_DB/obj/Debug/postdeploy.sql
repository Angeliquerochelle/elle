IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ProductTypeList' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[ProductTypeList]
    (
        [Id] INT IDENTITY(1,1) PRIMARY KEY, 
        [Name] VARCHAR(50) NULL
    );
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypeList] WHERE [Name] = 'Additional')
BEGIN
    INSERT INTO [dbo].[ProductTypeList] ([Name]) VALUES ('Additional');
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypeList] WHERE [Name] = 'Juice')
BEGIN
    INSERT INTO [dbo].[ProductTypeList] ([Name]) VALUES ('Juice');
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypeList] WHERE [Name] = 'Wine')
BEGIN
    INSERT INTO [dbo].[ProductTypeList] ([Name]) VALUES ('Wine');
END


IF NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE [Role_Name] = 'Admin')
BEGIN
    INSERT INTO [dbo].[Roles] ([Role_Name])
    VALUES ('Admin');
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE [Role_Name] = 'Staff')
BEGIN
    INSERT INTO [dbo].[Roles] ([Role_Name])
    VALUES ('Staff');
END

DECLARE @AdminRoleId INT,@StaffRoleId INT
;
SELECT @AdminRoleId = [Role_Id] FROM [dbo].[Roles] WHERE [Role_Name] = 'Admin';
SELECT @StaffRoleId = [Role_Id] FROM [dbo].[Roles] WHERE [Role_Name] = 'Staff';

IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [UserName] = 'SCC_CAFE_Admin_2024!')
BEGIN
    INSERT INTO [dbo].[Users] ([UserName], [FirstName], [LastName], [Email], [Password])
    VALUES ('SCC_CAFE_Admin_2024!', 'SCC', 'CAFE', 'scccafe2025@gmail.com', 'Adm1n!2024');
END
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE [UserName] = 'SCC_CAFE_Staff_2024!')
BEGIN
    INSERT INTO [dbo].[Users] ([UserName], [FirstName], [LastName], [Email], [Password])
    VALUES ('SCC_CAFE_Staff_2024!', 'SCC', 'CAFE', 'Staff@gmail.com', 'St4ff!2024');
END

DECLARE @AdminUserId INT, @StaffUserId INT;
SELECT @AdminUserId = [User_Id] FROM [dbo].[Users] WHERE [UserName] = 'SCC_CAFE_Admin_2024!';
SELECT @StaffUserId = [User_Id] FROM [dbo].[Users] WHERE [UserName] = 'SCC_CAFE_Staff_2024!';

IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRoles] WHERE [User_Id] = @AdminUserId AND [Role_Id] = @AdminRoleId)
BEGIN
    INSERT INTO [dbo].[UserRoles] ([User_Id], [Role_Id])
    VALUES (@AdminUserId, @AdminRoleId);
END

IF NOT EXISTS (SELECT 1 FROM [dbo].[UserRoles] WHERE [User_Id] = @StaffUserId AND [Role_Id] = @StaffRoleId)
BEGIN
    INSERT INTO [dbo].[UserRoles] ([User_Id], [Role_Id])
    VALUES (@StaffUserId, @StaffRoleId);
END
GO
