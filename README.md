# TrueSoft - Enterprise WinForms with SQL Database Project

## 🎯 What's New - Complete Professional Setup!

This solution includes **TWO projects**:

1. **TrueSoft** - WinForms application (C#)
2. **TrueSoft.Database** - SQL Database Project with:
   - Table definitions
   - Stored procedures
   - Post-deployment seed data

### ✨ Key Features:
- ✅ **Stored Procedures** instead of inline SQL
- ✅ **SQL Database Project** for version control
- ✅ **Dependency Injection** (Microsoft DI)
- ✅ **MVC Pattern** with Base Classes
- ✅ **Repository Pattern** using Dapper
- ✅ **Professional database deployment**

## 📁 Solution Structure

```
TrueSoft.sln                          ← Open this!
├── TrueSoft/                         ← WinForms Application
│   ├── TrueSoft.csproj
│   ├── Program.cs
│   ├── ServiceConfiguration.cs
│   ├── Models/
│   ├── Data/
│   │   ├── DatabaseInitializer.cs
│   │   └── Repositories/
│   │       ├── IProductRepository.cs
│   │       └── ProductRepository.cs    ← Uses stored procedures!
│   ├── Services/
│   ├── Controllers/
│   │   ├── BaseController.cs
│   │   └── ProductController.cs
│   ├── Views/
│   │   ├── BaseForm.cs
│   │   ├── ProductListForm.cs
│   │   └── ProductEditForm.cs
│   └── Controls/
│
└── TrueSoft.Database/                ← SQL Database Project
    ├── TrueSoft.Database.sqlproj
    ├── dbo/
    │   ├── Tables/
    │   │   ├── Products.sql
    │   │   └── Categories.sql
    │   └── StoredProcedures/
    │       ├── uspGetAllProducts.sql
    │       ├── uspGetProductById.sql
    │       ├── uspInsertProduct.sql
    │       ├── uspUpdateProduct.sql
    │       ├── uspDeleteProduct.sql
    │       └── uspSearchProducts.sql
    └── Scripts/
        └── Script.PostDeployment.sql   ← Seed data
```

## 🚀 Installation Steps

### Step 1: Copy to Your Repository
```
Extract zip → Copy all to C:\Users\48667\source\repos\TrueSoft
```

### Step 2: Open Solution in Visual Studio
```
Double-click: TrueSoft.sln
```

### Step 3: Publish Database (IMPORTANT!)
1. In Solution Explorer, right-click **TrueSoft.Database** project
2. Select **"Publish..."**
3. Click **"Edit..."** next to Target database connection
4. Server: **(localdb)\mssqllocaldb**
5. Database name: **TrueSoftDB**
6. Click **"Test Connection"** - should succeed
7. Click **"OK"**
8. Click **"Publish"**

Wait for: ✅ "Publish succeeded"

### Step 4: Run the Application
1. Set **TrueSoft** as startup project (right-click → Set as Startup Project)
2. Press **F5**

## 💾 Database - Stored Procedures

All data access uses stored procedures:

### Procedures Created:
```sql
uspGetAllProducts       -- Get all products
uspGetProductById       -- Get product by ID
uspInsertProduct        -- Add new product
uspUpdateProduct        -- Update existing product
uspDeleteProduct        -- Delete product
uspSearchProducts       -- Search products
```

### Example Repository Code:
```csharp
public async Task<IEnumerable<Product>> GetAllAsync()
{
    using var connection = new SqlConnection(_connectionString);
    return await connection.QueryAsync<Product>(
        "dbo.uspGetAllProducts",
        commandType: CommandType.StoredProcedure);
}
```

## 🎨 Benefits of This Approach

### SQL Database Project Benefits:
✅ **Version Control** - All database changes tracked in Git
✅ **Schema Validation** - Build errors for invalid SQL
✅ **Deployment Scripts** - Automated database updates
✅ **Seed Data** - Consistent test data
✅ **Team Collaboration** - Everyone uses same schema

### Stored Procedures Benefits:
✅ **Performance** - Pre-compiled execution plans
✅ **Security** - Protection against SQL injection
✅ **Maintainability** - Database logic in database
✅ **Reusability** - Can be called from multiple apps
✅ **Permissions** - Fine-grained access control

## 📖 Working with the Database

### View Database in Visual Studio:
1. View → SQL Server Object Explorer
2. Expand: (localdb)\mssqllocaldb → Databases → TrueSoftDB
3. See: Tables, Stored Procedures

### Modify a Stored Procedure:
1. Edit file in TrueSoft.Database project
2. Right-click project → Publish
3. Changes deployed automatically

### Add New Stored Procedure:
1. Right-click StoredProcedures folder
2. Add → Stored Procedure
3. Write your SQL
4. Publish database project
5. Update repository class to use it

## 🛠️ Troubleshooting

### "Database tables not found"
**Solution:** Publish the TrueSoft.Database project first!
- Right-click TrueSoft.Database
- Select Publish
- Publish to (localdb)\mssqllocaldb

### "Cannot connect to database"
**Solution:** Start LocalDB
```cmd
sqllocaldb start mssqllocaldb
```

### Build Errors in SQL Project
**Solution:** Check SQL syntax in stored procedures

## 🎓 Example: Adding a New Stored Procedure

### 1. Create SQL File:
`uspGetLowStockProducts.sql`
```sql
CREATE PROCEDURE [dbo].[uspGetLowStockProducts]
    @Threshold INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM Products WHERE Stock < @Threshold;
END
```

### 2. Add to Repository Interface:
```csharp
Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold);
```

### 3. Implement in Repository:
```csharp
public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold)
{
    using var connection = new SqlConnection(_connectionString);
    return await connection.QueryAsync<Product>(
        "dbo.uspGetLowStockProducts",
        new { Threshold = threshold },
        commandType: CommandType.StoredProcedure);
}
```

### 4. Publish Database!

## 🚀 Advanced Features

### Database Schema Changes:
1. Modify table in SQL project
2. Publish → Creates migration automatically

### Rollback:
1. SQL Database Project maintains history
2. Publish previous version

### Multiple Environments:
1. Create publish profiles
2. Dev, Test, Prod configurations

## 📚 Learn More

### Key Technologies:
- **SQL Database Project** (SSDT)
- **Stored Procedures**
- **Dapper ORM**
- **CommandType.StoredProcedure**

### Best Practices:
✅ Always use stored procedures for data access
✅ Version control database with SQL project
✅ Test locally before publishing
✅ Use parameters to prevent SQL injection
✅ Add indexes for better performance

---

**Happy Coding! 🚀**

This is a professional, enterprise-ready setup!
