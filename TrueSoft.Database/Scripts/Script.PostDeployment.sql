/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

-- Seed Categories
IF NOT EXISTS (SELECT 1 FROM [dbo].[Categories])
BEGIN
    INSERT INTO [dbo].[Categories] ([Name], [Description])
    VALUES 
        ('Electronics', 'Electronic devices and accessories'),
        ('Computers', 'Computer hardware and peripherals'),
        ('Audio', 'Audio equipment and accessories'),
        ('Gaming', 'Gaming consoles and accessories'),
        ('Mobile', 'Mobile phones and tablets');
    
    PRINT 'Categories seeded successfully.';
END

-- Seed Products
IF NOT EXISTS (SELECT 1 FROM [dbo].[Products])
BEGIN
    INSERT INTO [dbo].[Products] ([Name], [Description], [Price], [Stock], [CreatedAt])
    VALUES 
        ('Laptop', 'High-performance laptop with 16GB RAM and 512GB SSD', 1299.99, 15, GETDATE()),
        ('Wireless Mouse', 'Ergonomic wireless optical mouse with USB receiver', 29.99, 50, GETDATE()),
        ('Mechanical Keyboard', 'RGB mechanical gaming keyboard with Cherry MX switches', 89.99, 30, GETDATE()),
        ('4K Monitor', '27-inch 4K UHD display with HDR support', 449.99, 20, GETDATE()),
        ('Noise-Cancelling Headphones', 'Premium wireless headphones with active noise cancellation', 199.99, 25, GETDATE()),
        ('USB-C Hub', '7-in-1 USB-C hub with HDMI, USB 3.0, and SD card reader', 39.99, 40, GETDATE()),
        ('Webcam', '1080p HD webcam with built-in microphone', 59.99, 35, GETDATE()),
        ('External SSD', '1TB portable SSD with USB 3.1 Gen 2', 119.99, 28, GETDATE()),
        ('Desk Lamp', 'LED desk lamp with adjustable brightness and color temperature', 34.99, 45, GETDATE()),
        ('Cable Organizer', 'Desk cable management system with 5 clips', 12.99, 100, GETDATE());
    
    PRINT 'Products seeded successfully.';
END

PRINT 'Database initialization completed.';
GO
