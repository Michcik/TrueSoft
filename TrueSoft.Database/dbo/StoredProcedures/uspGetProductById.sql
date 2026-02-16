CREATE PROCEDURE [dbo].[uspGetProductById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        [Id],
        [Name],
        [Description],
        [Price],
        [Stock],
        [CreatedAt],
        [UpdatedAt]
    FROM [dbo].[Products]
    WHERE [Id] = @Id;
END
GO
