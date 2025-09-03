CREATE PROCEDURE [dbo].[State_SelectForLov]
AS
BEGIN
	SELECT S.[Id], S.[Name], S.[CountryId]
	FROM [State] S
END
