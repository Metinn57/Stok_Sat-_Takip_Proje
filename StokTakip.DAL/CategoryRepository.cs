using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StokTakip.Entity;

namespace StokTakip.DAL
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
    }
}
