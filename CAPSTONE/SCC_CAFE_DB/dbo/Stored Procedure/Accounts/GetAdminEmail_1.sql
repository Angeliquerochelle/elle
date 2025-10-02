CREATE PROCEDURE [dbo].[GetAdminEmail]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.Email AS Email
    FROM 
        Users u
    INNER JOIN 
        UserRoles ur ON u.User_Id = ur.User_Id
    INNER JOIN 
        Roles r ON ur.Role_Id = r.Role_Id
    WHERE 
        r.Role_Name = 'Admin';
END;
