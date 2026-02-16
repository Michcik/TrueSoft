CREATE TABLE [dbo].[Products]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [Name] NVARCHAR(200) NOT NULL,
    [Description] NVARCHAR(500) NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [Stock] INT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] DATETIME NULL,
    CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_Products_Stock] CHECK ([Stock] >= 0)
)

GO

CREATE NONCLUSTERED INDEX [IX_Products_Name] ON [dbo].[Products] ([Name])
GO

CREATE NONCLUSTERED INDEX [IX_Products_CreatedAt] ON [dbo].[Products] ([CreatedAt] DESC)
GO
