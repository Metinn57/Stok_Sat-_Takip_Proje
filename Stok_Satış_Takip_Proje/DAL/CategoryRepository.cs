using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Domain;

namespace DAL
{
    public class CategoryRepository
    {
        public List<Category> GetAll()
        {
            List<Category> list = new List<Category>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Categories WHERE IsActive = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Category
                        {
                            ID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        public bool Add(Category cat)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Categories (CategoryName) VALUES (@name)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", cat.CategoryName);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
