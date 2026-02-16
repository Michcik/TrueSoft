CREATE PROCEDURE [dbo].[uspDeleteProduct]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM [dbo].[Products]
    WHERE [Id] = @Id;
    
    -- Return rows affected
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
