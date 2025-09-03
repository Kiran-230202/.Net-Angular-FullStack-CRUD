CREATE PROCEDURE [dbo].[Citizen_SelectForList]
AS
BEGIN 
	EXEC DBO.[Country_SelectForLOV]
	EXEC DBO.[State_SelectForLOV]
	EXEC DBO.[City_SelectForLOV]
END