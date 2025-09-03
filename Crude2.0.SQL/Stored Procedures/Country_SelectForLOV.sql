CREATE PROCEDURE [dbo].[Country_SelectForLOV]
AS
BEGIN
	SELECT C.[Id], C.[Name]
	FROM [Country] C
END
