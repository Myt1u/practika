using System;
using Microsoft.Data.SqlClient;

namespace MosaicSystem.Core
{
    public class ProductionCalculator
    {
        private readonly string _connectionString;

        public ProductionCalculator(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Рассчитывает количество продукции, получаемой из сырья с учетом потерь
        /// </summary>
        /// <param name="productId">Идентификатор типа продукции</param>
        /// <param name="materialId">Идентификатор типа материала</param>
        /// <param name="rawMaterialAmount">Количество используемого сырья</param>
        /// <param name="param1">Первый параметр продукции</param>
        /// <param name="param2">Второй параметр продукции</param>
        /// <returns>Количество получаемой продукции или -1 при ошибке</returns>
        public int CalculateProductQuantity(
            int productId,
            int materialId,
            int rawMaterialAmount,
            double param1,
            double param2)
        {
            try
            {
                // Проверка входных параметров
                if (productId <= 0 || materialId <= 0 || rawMaterialAmount < 0 ||
                    param1 <= 0 || param2 <= 0)
                {
                    return -1;
                }

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    SqlCommand recipeCmd = new SqlCommand(
                        @"SELECT TOP 1 quantity_used 
                          FROM production 
                          WHERE product_id = @ProductId AND material_id = @MaterialId
                          ORDER BY usage_date DESC",
                        connection);
                    recipeCmd.Parameters.AddWithValue("@ProductId", productId);
                    recipeCmd.Parameters.AddWithValue("@MaterialId", materialId);

                    object recipeResult = recipeCmd.ExecuteScalar();
                    if (recipeResult == null || recipeResult == DBNull.Value)
                    {
                        return -1;
                    }

                    double materialPerUnit = Convert.ToDouble(recipeResult);
                    double effectiveMaterialPerUnit = materialPerUnit * param1 * param2;

                    if (effectiveMaterialPerUnit <= 0 || double.IsInfinity(effectiveMaterialPerUnit) || double.IsNaN(effectiveMaterialPerUnit))
                    {
                        return -1;
                    }

                    int productQuantity = (int)(rawMaterialAmount / effectiveMaterialPerUnit);
                    return productQuantity;
                }
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}