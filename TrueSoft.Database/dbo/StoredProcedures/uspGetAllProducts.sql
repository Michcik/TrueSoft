CREATE PROCEDURE [dbo].[uspGetAllProducts]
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
    ORDER BY [Name] ASC;
END
GO
