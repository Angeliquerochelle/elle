CREATE PROCEDURE [dbo].[Login]
	@UserName NVARCHAR(50),
    @Password NVARCHAR(50)
AS
	BEGIN
    SELECT [SCCCAFE].[UserName] AS UserName, [SCCCAFE].[Password] AS Password
    FROM [dbo].[Users] AS SCCCAFE
    WHERE [SCCCAFE].[UserName] = @UserName AND [SCCCAFE].[Password] = @Password;
END;