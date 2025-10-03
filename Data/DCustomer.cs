using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Entity;

namespace Data
{
    public class DCustomer
    {
        public int Create(Customer c)
        {
            using var cn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_insert_customer", cn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = c.Name });
            cmd.Parameters.Add(new SqlParameter("@address", SqlDbType.NVarChar, 255) { Value = c.Address });
            cmd.Parameters.Add(new SqlParameter("@phone", SqlDbType.NVarChar, 50) { Value = (object?)c.Phone ?? "" });

            cn.Open();
            var r = cmd.ExecuteScalar();
            int id = r is int v ? v : 0; c.CustomerID = id;
            return id;
        }

        public List<Customer> Read()
        {
            var list = new List<Customer>();
            using var cn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_list_customers", cn)
            { CommandType = CommandType.StoredProcedure };

            cn.Open();
            using var rd = cmd.ExecuteReader();

            int iId = rd.GetOrdinal("CustomerID");
            int iName = rd.GetOrdinal("Name");
            int iAddr = rd.GetOrdinal("Address");
            int iPhone = rd.GetOrdinal("Phone");

            int iActive = -1;
            for (int i = 0; i < rd.FieldCount; i++)
                if (rd.GetName(i).Equals("Active", System.StringComparison.OrdinalIgnoreCase))
                { iActive = i; break; }

            while (rd.Read())
            {
                list.Add(new Customer
                {
                    CustomerID = rd.GetInt32(iId),
                    Name = rd.GetString(iName),
                    Address = rd.GetString(iAddr),
                    Phone = rd.IsDBNull(iPhone) ? "" : rd.GetString(iPhone),
                    Active = iActive >= 0 ? rd.GetBoolean(iActive) : true
                });
            }
            return list;
        }

        public int Update(Customer c)
        {
            using var cn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_update_customer", cn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@customer_id", SqlDbType.Int) { Value = c.CustomerID });
            cmd.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar, 255) { Value = c.Name });
            cmd.Parameters.Add(new SqlParameter("@address", SqlDbType.NVarChar, 255) { Value = c.Address });
            cmd.Parameters.Add(new SqlParameter("@phone", SqlDbType.NVarChar, 50) { Value = (object?)c.Phone ?? "" });

            cn.Open();
            var r = cmd.ExecuteScalar();
            return r is int rows ? rows : 0;
        }

        public int Delete(int customerId) // soft delete
        {
            using var cn = new SqlConnection(Constant._connectionString);
            using var cmd = new SqlCommand("dbo.sp_delete_customer", cn)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add(new SqlParameter("@customer_id", SqlDbType.Int) { Value = customerId });

            cn.Open();
            var r = cmd.ExecuteScalar();
            return r is int rows ? rows : 0;
        }
    }
}
