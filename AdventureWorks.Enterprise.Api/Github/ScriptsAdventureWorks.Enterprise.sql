use AdventureWorks2014
GO
-- =============================================================
-- Quick sanity samples (can be removed in production)
-- =============================================================
SELECT TOP 5 * FROM HumanResources.Employee;
SELECT TOP 5 * FROM HumanResources.Department;
SELECT TOP 5 * FROM HumanResources.EmployeeDepartmentHistory;
SELECT TOP 5 * FROM Sales.SalesOrderHeader;
SELECT TOP 5 * FROM Sales.SalesOrderDetail;
SELECT TOP 5 * FROM Sales.Customer;
SELECT TOP 5 * FROM Sales.SalesPerson;
SELECT TOP 5 * FROM Production.Product;
SELECT TOP 5 * FROM Production.ProductInventory;
SELECT TOP 5 * FROM Production.WorkOrder;
SELECT TOP 5 * FROM Production.ProductSubcategory;
GO

-- =============================================================
-- STORED PROCEDURES FOR REPORTING (Used by ReportsController)
-- =============================================================

/*******************************************************************************************
 Human Resources: Employees with longest tenure in their current department
*******************************************************************************************/
IF OBJECT_ID('[dbo].[usp_GetEmployeesWithLongestTenureInCurrentDepartment]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetEmployeesWithLongestTenureInCurrentDepartment];
GO
CREATE PROCEDURE [dbo].[usp_GetEmployeesWithLongestTenureInCurrentDepartment]
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH CurrentDept AS (
        SELECT edh.BusinessEntityID, edh.DepartmentID, edh.StartDate,
               ROW_NUMBER() OVER (PARTITION BY edh.BusinessEntityID ORDER BY edh.StartDate DESC) AS rn
        FROM HumanResources.EmployeeDepartmentHistory edh
        WHERE edh.EndDate IS NULL
    )
    SELECT TOP 50 
        e.BusinessEntityID,
        e.LoginID,
        e.JobTitle,
        e.HireDate,
        d.Name        AS DepartmentName,
        d.GroupName   AS DepartmentGroup,
        c.StartDate   AS DepartmentStartDate,
        DATEDIFF(DAY, c.StartDate, GETDATE()) AS DaysInCurrentDepartment,
        CAST(DATEDIFF(DAY, c.StartDate, GETDATE()) / 365.0 AS DECIMAL(10,2)) AS YearsInCurrentDepartment
    FROM CurrentDept c
    INNER JOIN HumanResources.Employee e ON e.BusinessEntityID = c.BusinessEntityID AND c.rn = 1
    INNER JOIN HumanResources.Department d ON d.DepartmentID = c.DepartmentID
    ORDER BY DaysInCurrentDepartment DESC;
END
GO

/*******************************************************************************************
 Sales: Top 10 Best Selling Products (quantity + revenue). Optional date range.
*******************************************************************************************/
IF OBJECT_ID('[dbo].[usp_GetTop10BestSellingProducts]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetTop10BestSellingProducts];
GO
CREATE PROCEDURE [dbo].[usp_GetTop10BestSellingProducts]
    @StartDate DATETIME = NULL,
    @EndDate   DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @StartDate IS NULL
        SELECT @StartDate = MIN(OrderDate) FROM Sales.SalesOrderHeader;
    IF @EndDate IS NULL
        SELECT @EndDate = MAX(OrderDate) FROM Sales.SalesOrderHeader;

    ;WITH FilteredOrders AS (
        SELECT soh.SalesOrderID, soh.OrderDate
        FROM Sales.SalesOrderHeader soh
        WHERE soh.OrderDate BETWEEN @StartDate AND @EndDate
          AND soh.Status IN (1,2,3,4,5) -- valid statuses
    )
    SELECT TOP 10
        p.ProductID,
        p.Name                        AS ProductName,
        p.ProductNumber,
        ps.Name                       AS SubcategoryName,
        SUM(d.OrderQty)               AS TotalQuantitySold,
        COUNT(DISTINCT fo.SalesOrderID) AS NumberOfOrders,
        SUM(d.LineTotal)              AS TotalRevenue,
        AVG(d.UnitPrice)              AS AverageUnitPrice,
        MIN(fo.OrderDate)             AS FirstOrderDate,
        MAX(fo.OrderDate)             AS LastOrderDate
    FROM FilteredOrders fo
    INNER JOIN Sales.SalesOrderDetail d ON d.SalesOrderID = fo.SalesOrderID
    INNER JOIN Production.Product p ON p.ProductID = d.ProductID
    LEFT  JOIN Production.ProductSubcategory ps ON ps.ProductSubcategoryID = p.ProductSubcategoryID
    GROUP BY p.ProductID, p.Name, p.ProductNumber, ps.Name
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO

/*******************************************************************************************
 Production: Low Inventory Products
   NOTE: Min/Max over SMALLINT -> explicit CAST to INT so EF can map to int properties.
*******************************************************************************************/
IF OBJECT_ID('[dbo].[usp_GetLowInventoryProducts]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetLowInventoryProducts];
GO
CREATE PROCEDURE [dbo].[usp_GetLowInventoryProducts]
    @InventoryThreshold INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Inv AS (
        SELECT 
            pi.ProductID,
            SUM(pi.Quantity)        AS TotalInventory,      -- SUM(smallint) -> int
            COUNT(*)                AS LocationCount,
            CAST(MIN(pi.Quantity) AS INT) AS MinLocationQuantity, -- force int
            CAST(MAX(pi.Quantity) AS INT) AS MaxLocationQuantity  -- force int
        FROM Production.ProductInventory pi
        GROUP BY pi.ProductID
    )
    SELECT 
        p.ProductID,
        p.Name              AS ProductName,
        p.ProductNumber,
        ps.Name             AS SubcategoryName,
        p.SafetyStockLevel,
        p.ReorderPoint,
        ISNULL(Inv.TotalInventory,0)              AS TotalInventory,
        ISNULL(Inv.LocationCount,0)               AS LocationCount,
        ISNULL(Inv.MinLocationQuantity,0)         AS MinLocationQuantity,
        ISNULL(Inv.MaxLocationQuantity,0)         AS MaxLocationQuantity,
        p.ListPrice,
        p.StandardCost,
        CASE 
            WHEN Inv.TotalInventory IS NULL THEN 'No Inventory'
            WHEN Inv.TotalInventory <= p.SafetyStockLevel THEN 'Below Safety'
            WHEN Inv.TotalInventory <= p.ReorderPoint THEN 'Below Reorder'
            ELSE 'OK'
        END AS InventoryStatus,
        CASE 
            WHEN p.SellEndDate IS NOT NULL AND p.SellEndDate < GETDATE() THEN 'Ended'
            WHEN p.DiscontinuedDate IS NOT NULL THEN 'Discontinued'
            ELSE 'Active'
        END AS ProductStatus
    FROM Production.Product p
    LEFT JOIN Inv ON Inv.ProductID = p.ProductID
    LEFT JOIN Production.ProductSubcategory ps ON ps.ProductSubcategoryID = p.ProductSubcategoryID
    WHERE (Inv.TotalInventory IS NULL OR Inv.TotalInventory < @InventoryThreshold)
    ORDER BY Inv.TotalInventory ASC;
END
GO

/*******************************************************************************************
 Sales: Performance by Territory (optional year)
*******************************************************************************************/
IF OBJECT_ID('[dbo].[usp_GetSalesPerformanceByTerritory]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetSalesPerformanceByTerritory];
GO
CREATE PROCEDURE [dbo].[usp_GetSalesPerformanceByTerritory]
    @Year INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Year IS NULL
        SELECT @Year = YEAR(GETDATE());

    ;WITH Filtered AS (
        SELECT *
        FROM Sales.SalesOrderHeader soh
        WHERE YEAR(soh.OrderDate) = @Year
          AND soh.Status IN (1,2,3,4,5)
    )
    SELECT 
        TerritoryID,
        COUNT(*)                   AS OrderCount,
        COUNT(DISTINCT CustomerID) AS UniqueCustomers,
        SUM(SubTotal)              AS TotalSubTotal,
        SUM(TaxAmt)                AS TotalTax,
        SUM(Freight)               AS TotalFreight,
        SUM(SubTotal + TaxAmt + Freight) AS TotalSales,
        AVG(SubTotal + TaxAmt + Freight) AS AverageOrderValue
    FROM Filtered
    GROUP BY TerritoryID
    ORDER BY TotalSales DESC;
END
GO

/*******************************************************************************************
 Human Resources: Employee Department History Report (optional BusinessEntityID)
*******************************************************************************************/
IF OBJECT_ID('[dbo].[usp_GetEmployeeDepartmentHistoryReport]', 'P') IS NOT NULL
    DROP PROCEDURE [dbo].[usp_GetEmployeeDepartmentHistoryReport];
GO
CREATE PROCEDURE [dbo].[usp_GetEmployeeDepartmentHistoryReport]
    @BusinessEntityID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        e.BusinessEntityID,
        e.LoginID,
        e.JobTitle,
        e.HireDate,
        d.Name        AS DepartmentName,
        d.GroupName   AS DepartmentGroup,
        edh.StartDate AS StartDate,
        edh.EndDate   AS EndDate,
        DATEDIFF(DAY, edh.StartDate, ISNULL(edh.EndDate, GETDATE())) AS DaysInDepartment,
        CASE WHEN edh.EndDate IS NULL THEN 'Current' ELSE 'Past' END AS Status
    FROM HumanResources.EmployeeDepartmentHistory edh
    INNER JOIN HumanResources.Employee e ON e.BusinessEntityID = edh.BusinessEntityID
    INNER JOIN HumanResources.Department d ON d.DepartmentID = edh.DepartmentID
    WHERE (@BusinessEntityID IS NULL OR e.BusinessEntityID = @BusinessEntityID)
    ORDER BY e.BusinessEntityID, edh.StartDate DESC;
END
GO