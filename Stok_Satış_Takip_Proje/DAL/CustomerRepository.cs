using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using MySql.Data.MySqlClient;
using StokTakip.UI.Domain;

namespace StokTakip.UI.DAL
{
    public class CustomerRepository
    {
        public int Add(Customer c)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Customers (FullName, Phone, Address) VALUES (@name, @phone, @addr); SELECT LAST_INSERT_ID();";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", c.FullName);
                cmd.Parameters.AddWithValue("@phone", c.Phone);
                cmd.Parameters.AddWithValue("@addr", c.Address);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Update(Customer c)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Customers SET FullName=@name, Phone=@phone, Address=@addr WHERE CustomerID=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", c.FullName);
                cmd.Parameters.AddWithValue("@phone", c.Phone);
                cmd.Parameters.AddWithValue("@addr", c.Address);
                cmd.Parameters.AddWithValue("@id", c.CustomerID);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Customers SET IsActive = 0 WHERE CustomerID=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Customer> GetDeletedCustomers()
        {
            List<Customer> list = new List<Customer>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Customers WHERE IsActive = 0"; 
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            FullName = reader["FullName"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            IsActive = false
                        });
                    }
                }
            }
            return list;
        }

        public bool Restore(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Customers SET IsActive = 1 WHERE CustomerID=@id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<Customer> GetAll()
        {
            List<Customer> list = new List<Customer>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Customers WHERE IsActive = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["CustomerID"]),
                            FullName = reader["FullName"].ToString(),
                            Phone = reader["Phone"].ToString(),
                            Address = reader["Address"].ToString()
                        });
                    }
                }
            }
            return list;
        }
    }
}
