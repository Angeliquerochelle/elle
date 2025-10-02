CREATE PROCEDURE [dbo].[FindAccountById]
    @User_Id int
AS
BEGIN
    SELECT [U].[User_Id], 
           [U].[FirstName], 
           [U].[LastName], 
           [U].[UserName], 
           [U].[Email], 
           [U].[FirstName] + ' ' + [U].[UserName] AS FullName,
           [R].[Role_Name] AS Role, 
           [U].[Password] 
    FROM [dbo].[Users] AS U
    JOIN [dbo].[UserRoles] AS UR ON UR.User_Id = U.User_Id
    JOIN [dbo].[Roles] AS R ON UR.Role_Id = R.Role_Id
    WHERE U.User_Id = @User_Id
END;
