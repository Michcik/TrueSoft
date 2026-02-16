CREATE TABLE [dbo].[Categories]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [UK_Categories_Name] UNIQUE ([Name])
)

GO

CREATE NONCLUSTERED INDEX [IX_Categories_Name] ON [dbo].[Categories] ([Name])
GO
