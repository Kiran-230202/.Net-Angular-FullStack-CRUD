CREATE TABLE [dbo].[City] (
    [Id]      INT           IDENTITY (1, 1) NOT NULL,
    [Name]    NVARCHAR (50) NULL,
    [StateId] INT           NULL,
    CONSTRAINT [PK_City_1] PRIMARY KEY CLUSTERED ([Id] ASC)
);

