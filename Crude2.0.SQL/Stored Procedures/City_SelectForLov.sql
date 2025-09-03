CREATE PROCEDURE [dbo].[City_SelectForLov]
AS
BEGIN
	SELECT C.[Id], C.[Name], C.[StateId]
	FROM [City] C
END
