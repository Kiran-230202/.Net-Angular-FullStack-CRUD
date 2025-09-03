CREATE TABLE [dbo].[Citizen] (
    [Id]         INT           IDENTITY (1, 1) NOT NULL,
    [FirstName]  NVARCHAR (50) NULL,
    [LastName]   NVARCHAR (50) NULL,
    [CountryId]  INT           NULL,
    [StateId]    INT           NULL,
    [CityId]     INT           NULL,
    [Gender]     BIT           NULL,
    [Email]      NVARCHAR (50) NULL,
    [Phone]      NVARCHAR (15) NULL,
    [DOB]        DATE          NULL,
    [PostalCode] NVARCHAR (20) NULL,
    CONSTRAINT [PK_Citizen] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Citizen_Citizen] FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Country] ([Id]),
    CONSTRAINT [FK_Citizen_City] FOREIGN KEY ([CityId]) REFERENCES [dbo].[City] ([Id]),
    CONSTRAINT [FK_Citizen_State] FOREIGN KEY ([StateId]) REFERENCES [dbo].[State] ([Id])
);

