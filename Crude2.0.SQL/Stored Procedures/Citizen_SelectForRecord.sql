CREATE PROCEDURE [dbo].[Citizen_SelectForRecord]
	@Id INT 
AS
BEGIN
	SELECT C.[Id], C.[FirstName], C.[LastName], C.[Email], C.[CountryId], C.[StateId], C.[CityId], C.[Gender], C.[Phone], C.[DOB], C.[PostalCode]
	FROM [Citizen] C WITH (NOLOCK)
	WHERE [Id] = @Id;
END
