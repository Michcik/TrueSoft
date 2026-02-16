CREATE PROCEDURE [dbo].[uspInsertProduct]
    @Name NVARCHAR(200),
    @Description NVARCHAR(500),
    @Price DECIMAL(18,2),
    @Stock INT,
    @CreatedAt DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [dbo].[Products]
    (
        [Name],
        [Description],
        [Price],
        [Stock],
        [CreatedAt]
    )
    VALUES
    (
        @Name,
        @Description,
        @Price,
        @Stock,
        @CreatedAt
    );
    
    -- Return the new ID
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO
