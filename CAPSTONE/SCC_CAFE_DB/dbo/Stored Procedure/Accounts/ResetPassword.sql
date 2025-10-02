CREATE PROCEDURE [dbo].[ResetPassword]
	@Password VARCHAR(100),
	@Email VARCHAR(100)
AS
BEGIN
SET NOCOUNT ON;

    UPDATE Users
    SET 
	Password = @Password
	WHERE Email = @Email
	
	END;
