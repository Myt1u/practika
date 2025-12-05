using System;
using System.Windows;
using MosaicSystem.Services;

namespace MosaicSystem.Services
{
    public class NotificationService
    {
        private readonly DatabaseService _databaseService;

        public NotificationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            CheckLowStockMaterials();
            CheckPrepaymentDeadlines();
        }

        public void CheckLowStockMaterials()
        {
            var lowStockMaterials = _databaseService.GetLowStockMaterials();

            if (lowStockMaterials.Rows.Count > 0)
            {
                string message = $"Внимание! Низкие остатки материалов:\n";
                foreach (System.Data.DataRow row in lowStockMaterials.Rows)
                {
                    string materialName = row["Name"].ToString();
                    decimal currentStock = Convert.ToDecimal(row["CurrentStock"]);
                    decimal minStock = Convert.ToDecimal(row["MinStockLevel"]);
                    message += $"- {materialName}: {currentStock} (минимум: {minStock})\n";
                }

                MessageBox.Show(message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        public void CheckPrepaymentDeadlines()
        {
            var query = @"
                SELECT 
                    o.order_id AS OrderID, 
                    p.company_name AS CompanyName, 
                    o.total_amount AS TotalAmount, 
                    o.prepayment_date AS PrepaymentDate
                FROM orders o
                INNER JOIN partners p ON o.partner_id = p.partner_id
                WHERE o.status = 'created'
                  AND o.prepayment_date IS NOT NULL
                  AND DATEDIFF(day, GETDATE(), o.prepayment_date) BETWEEN 0 AND 2";

            var orders = _databaseService.ExecuteQuery(query);

            if (orders.Rows.Count > 0)
            {
                string message = $"Внимание! Истекают сроки предоплаты для заказов:\n";
                foreach (System.Data.DataRow row in orders.Rows)
                {
                    var company = row["CompanyName"].ToString();
                    var orderId = row["OrderID"].ToString();
                    var prepaymentDate = Convert.ToDateTime(row["PrepaymentDate"]).ToShortDateString();
                    var amount = row["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAmount"]).ToString("C") : "не указана";
                    message += $"- Заказ #{orderId} ({company}): сумма {amount}, дата предоплаты {prepaymentDate}\n";
                }

                MessageBox.Show(message, "Предупреждение о предоплате", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}