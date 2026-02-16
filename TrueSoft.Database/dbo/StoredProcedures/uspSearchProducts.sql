CREATE PROCEDURE [dbo].[uspSearchProducts]
    @SearchTerm NVARCHAR(200)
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
    WHERE 
        [Name] LIKE '%' + @SearchTerm + '%'
        OR [Description] LIKE '%' + @SearchTerm + '%'
    ORDER BY [Name] ASC;
END
GO
