CREATE PROCEDURE [dbo].[UpdateAdminInfo]
    @User_Id INT,
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @UserName VARCHAR(100),
    @Email VARCHAR(150),
    @Password VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Users
    SET 
        FirstName = @FirstName,
        LastName = @LastName,
        UserName = @UserName,
        Email = @Email,
        Password = @Password
    WHERE User_Id = @User_Id;

END;
