CREATE PROCEDURE [dbo].[Citizen_Update]
	@Id		INT,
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
	IF NOT EXISTS (SELECT [Id] FROM [Citizen] WHERE [Email] = @Email AND [Id] != @Id)
	BEGIN
		UPDATE [Citizen]
		SET [FirstName] = @FirstName,
			[LastName] = @LastName,
			[CountryId] = @CountryId,
			[StateId] = @StateId,
			[CityId] = @CityId,
			[Gender] = @Gender,
			[Email] = @Email,
			[Phone] = @Phone,
			[DOB] = @DOB,
			[PostalCode] = @PostalCode
		WHERE [Id] = @Id;
	END
	ELSE
	BEGIN
		SET @Id = 0;
	END
	SELECT @Id;
END
