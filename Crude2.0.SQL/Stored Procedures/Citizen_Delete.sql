CREATE PROCEDURE [dbo].[Citizen_Delete]
	@Id INT
AS
BEGIN
	DELETE FROM [Citizen] 
	WHERE [Id] = @Id;
END
