CREATE PROCEDURE [dbo].[Citizen_Insert]
	@FirstName	NVARCHAR(50),
	@LastName	NVARCHAR(50),
	@CountryId	INT,
	@StateId	INT,
	@CityId		INT,
	@Gender		BIT,
	@Email		NVARCHAR(50),
	@Phone		NVARCHAR(15),
	@DOB		DATE,
	@PostalCode NVARCHAR(20)
AS
BEGIN
	DECLARE @Id INT;
	IF NOT EXISTS (SELECT [Id] FROM [Citizen] WHERE [Email] = @Email)
	BEGIN
		INSERT INTO [Citizen]
		(
			[FirstName],
			[LastName],
			[CountryId],
			[StateId],
			[CityId],
			[Gender],
			[Email],
			[Phone],
			[DOB],
			[PostalCode]
		)VALUES(
			@FirstName,
			@LastName,
			@CountryId,
			@StateId,
			@CityId,
			@Gender,
			@Email,
			@Phone,
			@DOB,
			@PostalCode
		);
		SET @Id = SCOPE_IDENTITY();
	END
	ELSE
	BEGIN
		SET @Id = 0;
	END
	SELECT @Id;
END
