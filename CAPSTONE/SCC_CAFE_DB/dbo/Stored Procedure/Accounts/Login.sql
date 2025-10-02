CREATE PROCEDURE [dbo].[Login]
    @UserNameOrEmail NVARCHAR(MAX),
    @Password NVARCHAR(100)
AS
BEGIN
    SELECT [U].[User_Id], 
           [U].[FirstName], 
           [U].[LastName], 
           [U].[UserName], 
           [U].[Email], 
           [U].[FirstName] + ' ' + [U].[UserName] AS FullName,
           [R].[Role_Name] AS Role 
    FROM [dbo].[Users] AS U
    JOIN [dbo].[UserRoles] AS UR ON UR.User_Id = U.User_Id
    JOIN [dbo].[Roles] AS R ON UR.Role_Id = R.Role_Id
    WHERE (U.Email = @UserNameOrEmail OR U.UserName = @UserNameOrEmail)  
    AND U.Password = @Password;
END;
