CREATE PROCEDURE [dbo].[InsertUserLogs]
    @Role VARCHAR(50),
    @FirstName VARCHAR(50),
    @LastName VARCHAR(50),
    @UserName VARCHAR(100),
    @Email VARCHAR(100)
AS
BEGIN
    DECLARE @CurrentDateTime DATETIME;

    SET @CurrentDateTime = DATEADD(HOUR, 8, SYSUTCDATETIME());

    INSERT INTO LoginRecords ([Role], FirstName, LastName, UserName, Email, [Date])
    VALUES (@Role, @FirstName, @LastName, @UserName, @Email, @CurrentDateTime);
END;
