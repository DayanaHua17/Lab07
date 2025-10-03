using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Entity;

namespace Data
{
    public class DProduct
    {
        public int Create(Product product)
        {
            using var conn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_insert_product", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = product.Name });
            cmd.Parameters.Add(new SqlParameter("@price", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = product.Price });
            cmd.Parameters.Add(new SqlParameter("@stock", SqlDbType.Int) { Value = product.Stock });

            conn.Open();
            var result = cmd.ExecuteScalar(); // SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewProductID
            int newId = (result is int id) ? id : 0;
            product.ProductID = newId;
            return newId;
        }

        public List<Product> Read()
        {
            var products = new List<Product>();

            using var conn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_list_products", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();

            int iProductID = reader.GetOrdinal("ProductID");
            int iName = reader.GetOrdinal("Name");
            int iPrice = reader.GetOrdinal("Price");
            int iStock = reader.GetOrdinal("Stock");
            int iActive = reader.GetOrdinal("Active");

            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductID = reader.GetInt32(iProductID),
                    Name = reader.GetString(iName),
                    Price = reader.GetDecimal(iPrice),
                    Stock = reader.GetInt32(iStock),
                    Active = reader.GetBoolean(iActive)
                });
            }
            return products;
        }

        public int Update(Product product)
        {
            using var conn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_update_product", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@product_id", SqlDbType.Int) { Value = product.ProductID });
            cmd.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = product.Name });
            cmd.Parameters.Add(new SqlParameter("@price", SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = product.Price });
            cmd.Parameters.Add(new SqlParameter("@stock", SqlDbType.Int) { Value = product.Stock });

            conn.Open();
            var result = cmd.ExecuteScalar(); // SELECT @@ROWCOUNT
            return result is int rows ? rows : 0;
        }

        public int Delete(int productId) // eliminación lógica (active=0)
        {
            using var conn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_delete_product", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@product_id", SqlDbType.Int) { Value = productId });

            conn.Open();
            var result = cmd.ExecuteScalar(); // SELECT @@ROWCOUNT
            return result is int rows ? rows : 0;
        }
    }
}
