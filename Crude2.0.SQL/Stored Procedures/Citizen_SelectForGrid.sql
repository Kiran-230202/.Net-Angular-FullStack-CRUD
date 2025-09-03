CREATE PROCEDURE [dbo].[Citizen_SelectForGrid]
AS
BEGIN
	SELECT C.[Id], C.[FirstName], C.[LastName], C.[Email], C.[CountryId], CO.[Name] AS CountryName, C.[StateId], S.[Name] AS StateName , C.[CityId], CI.[Name] AS CityName, G.[Value] As GenderValue, C.[Phone], C.[DOB], C.[PostalCode]
	FROM [Citizen] C WITH (NOLOCK)
		INNER JOIN [Country] CO 
		ON C.[CountryId] = CO.[Id]
		INNER JOIN [State] S
		ON C.[StateId] = S.[Id]
		INNER JOIN [City] CI
		ON C.[CityId] = CI.[Id]
		INNER JOIN [Gender] G
		on C.[Gender] = G.[Id]
END