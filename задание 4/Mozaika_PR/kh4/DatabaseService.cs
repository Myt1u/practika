using Microsoft.Data.SqlClient;
using System.Data;
using System;

namespace MosaicSystem.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    DataTable result = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(result);
                    }
                    return result;
                }
            }
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    connection.Open();
                    return command.ExecuteScalar();
                }
            }
        }

        // Специализированные методы для подсистем
        public DataTable GetProducts()
        {
            const string query = @"
                SELECT 
                    product_id    AS ProductID,
                    article       AS Article,
                    product_type  AS ProductType,
                    name          AS Name,
                    description   AS Description,
                    min_price     AS MinPartnerPrice,
                    package_length AS PackageSizeL,
                    package_width  AS PackageSizeW,
                    package_height AS PackageSizeH,
                    weight_net     AS WeightWithoutPackage,
                    weight_gross   AS WeightWithPackage,
                    certificate        AS Certificate,
                    standard_number    AS StandardNumber,
                    production_time    AS ProductionTimeHours,
                    cost_price         AS ProductionCost,
                    workshop_number    AS WorkshopNumber,
                    workers_count      AS WorkersCount
                FROM products
                ORDER BY name";

            return ExecuteQuery(query);
        }

        public DataTable GetMaterials()
        {
            const string query = @"
                SELECT 
                    material_id AS MaterialID,
                    material_type AS MaterialType,
                    name,
                    supplier_id,
                    package_qty,
                    unit_measure,
                    description,
                    image,
                    price AS UnitCost,
                    stock_qty AS CurrentStock,
                    min_stock AS MinStockLevel
                FROM materials
                ORDER BY name";

            return ExecuteQuery(query);
        }

        public DataTable GetPartners()
        {
            const string query = @"
                SELECT
                    partner_id   AS PartnerID,
                    partner_type AS PartnerType,
                    company_name AS CompanyName,
                    legal_address AS LegalAddress,
                    inn          AS TaxID,
                    director_name AS DirectorName,
                    phone,
                    email,
                    rating,
                    sales_points AS SalesPoints,
                    created_date AS CreatedDate
                FROM partners
                ORDER BY company_name";

            return ExecuteQuery(query);
        }

        public DataTable GetEmployees()
        {
            const string query = @"
                SELECT 
                    employee_id   AS EmployeeID,
                    full_name     AS FullName,
                    birth_date    AS BirthDate,
                    passport      AS Passport,
                    bank_details  AS BankDetails,
                    family_status AS FamilyStatus,
                    health_status AS HealthStatus,
                    hire_date     AS HireDate,
                    position
                FROM employees
                ORDER BY full_name";

            return ExecuteQuery(query);
        }

        public DataTable GetSuppliersForMaterial(int materialId)
        {
            const string query = @"
                SELECT 
                    s.supplier_id   AS SupplierID,
                    s.company_name  AS SupplierName,
                    s.supplier_type AS SupplierType,
                    s.inn,
                    s.contact_info  AS ContactInfo,
                    s.rating
                FROM suppliers s
                INNER JOIN materials m ON m.supplier_id = s.supplier_id
                WHERE m.material_id = @MaterialID";

            SqlParameter[] parameters = { new SqlParameter("@MaterialID", materialId) };
            return ExecuteQuery(query, parameters);
        }

        public DataTable GetAllSuppliers()
        {
            const string query = @"
                SELECT 
                    supplier_id   AS SupplierID,
                    company_name  AS SupplierName,
                    supplier_type AS SupplierType,
                    inn,
                    contact_info  AS ContactInfo,
                    rating
                FROM suppliers
                ORDER BY company_name";

            return ExecuteQuery(query);
        }

        public DataTable GetLowStockMaterials()
        {
            const string query = @"
                SELECT 
                    material_id AS MaterialID,
                    name,
                    stock_qty AS CurrentStock,
                    min_stock AS MinStockLevel
                FROM materials
                WHERE stock_qty <= min_stock
                ORDER BY stock_qty ASC";

            return ExecuteQuery(query);
        }

        public void UpdateMaterialStock(int materialId, int quantityDelta)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaterialID", materialId),
                new SqlParameter("@Quantity", quantityDelta)
            };

            ExecuteNonQuery(@"
                UPDATE materials 
                SET stock_qty = stock_qty + @Quantity 
                WHERE material_id = @MaterialID", parameters);
        }

        public void AddWarehouseOperation(int materialId, string operationType, int quantity, DateTime operationDate, int employeeId, int? orderId = null)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaterialID", materialId),
                new SqlParameter("@OperationType", operationType),
                new SqlParameter("@Quantity", quantity),
                new SqlParameter("@OperationDate", operationDate),
                new SqlParameter("@EmployeeID", employeeId),
                new SqlParameter("@OrderID", (object?)orderId ?? DBNull.Value)
            };

            ExecuteNonQuery(@"
                INSERT INTO warehouse_operations (material_id, operation_type, quantity, operation_date, employee_id, order_id)
                VALUES (@MaterialID, @OperationType, @Quantity, @OperationDate, @EmployeeID, @OrderID)", parameters);
        }

        public DataTable GetProductionOrdersReport(DateTime? startDate, DateTime? endDate)
        {
            const string query = @"
                SELECT 
                    o.order_id      AS OrderID,
                    p.company_name  AS Partner,
                    e.full_name     AS Manager,
                    o.order_date    AS OrderDate,
                    o.status        AS Status,
                    o.total_amount  AS TotalAmount,
                    o.completion_date AS CompletionDate
                FROM orders o
                LEFT JOIN partners p ON o.partner_id = p.partner_id
                LEFT JOIN employees e ON o.manager_id = e.employee_id
                WHERE (@StartDate IS NULL OR o.order_date >= @StartDate)
                  AND (@EndDate   IS NULL OR o.order_date <= @EndDate)
                ORDER BY o.order_date DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@StartDate", (object?)startDate ?? DBNull.Value),
                new SqlParameter("@EndDate", (object?)endDate ?? DBNull.Value)
            };

            return ExecuteQuery(query, parameters);
        }

        public DataTable GetMaterialsStockReport()
        {
            const string query = @"
                SELECT 
                    material_id AS MaterialID,
                    name        AS MaterialName,
                    material_type AS MaterialType,
                    stock_qty   AS StockQty,
                    min_stock   AS MinStock,
                    CASE 
                        WHEN stock_qty < min_stock THEN N'Ниже минимума'
                        WHEN stock_qty = min_stock THEN N'На границе'
                        ELSE N'Достаточно'
                    END AS StockStatus
                FROM materials
                ORDER BY name";

            return ExecuteQuery(query);
        }

        public DataTable GetSalesByPartnerReport(DateTime? startDate, DateTime? endDate)
        {
            const string query = @"
                SELECT 
                    p.company_name AS Partner,
                    COUNT(o.order_id) AS OrdersCount,
                    SUM(ISNULL(o.total_amount, 0)) AS TotalAmount,
                    MIN(o.order_date) AS FirstOrderDate,
                    MAX(o.order_date) AS LastOrderDate
                FROM orders o
                INNER JOIN partners p ON o.partner_id = p.partner_id
                WHERE (@StartDate IS NULL OR o.order_date >= @StartDate)
                  AND (@EndDate   IS NULL OR o.order_date <= @EndDate)
                GROUP BY p.company_name
                ORDER BY TotalAmount DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@StartDate", (object?)startDate ?? DBNull.Value),
                new SqlParameter("@EndDate", (object?)endDate ?? DBNull.Value)
            };

            return ExecuteQuery(query, parameters);
        }

        public DataTable GetWarehouseOperationsReport(DateTime? startDate, DateTime? endDate)
        {
            const string query = @"
                SELECT 
                    wo.operation_id   AS OperationID,
                    m.name            AS Material,
                    wo.operation_type AS OperationType,
                    wo.quantity       AS Quantity,
                    wo.operation_date AS OperationDate,
                    e.full_name       AS Employee,
                    wo.order_id       AS RelatedOrderID
                FROM warehouse_operations wo
                LEFT JOIN materials m ON wo.material_id = m.material_id
                LEFT JOIN employees e ON wo.employee_id = e.employee_id
                WHERE (@StartDate IS NULL OR wo.operation_date >= @StartDate)
                  AND (@EndDate   IS NULL OR wo.operation_date <= @EndDate)
                ORDER BY wo.operation_date DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@StartDate", (object?)startDate ?? DBNull.Value),
                new SqlParameter("@EndDate", (object?)endDate ?? DBNull.Value)
            };

            return ExecuteQuery(query, parameters);
        }
    }
}