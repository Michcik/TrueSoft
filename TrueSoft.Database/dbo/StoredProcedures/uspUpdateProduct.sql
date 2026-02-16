CREATE PROCEDURE [dbo].[uspUpdateProduct]
    @Id INT,
    @Name NVARCHAR(200),
    @Description NVARCHAR(500),
    @Price DECIMAL(18,2),
    @Stock INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [dbo].[Products]
    SET 
        [Name] = @Name,
        [Description] = @Description,
        [Price] = @Price,
        [Stock] = @Stock,
        [UpdatedAt] = GETDATE()
    WHERE [Id] = @Id;
    
    -- Return rows affected
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
