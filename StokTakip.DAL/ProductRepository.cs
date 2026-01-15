using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StokTakip.Entity;

namespace StokTakip.DAL
{
    public class ProductRepository : IRepository<Product>
    {
      
        public List<Product> GetAll()
        {
            List<Product> list = new List<Product>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                
                string sql = "SELECT p.*, c.CategoryName FROM Products p LEFT JOIN Categories c ON p.CategoryID = c.CategoryID WHERE p.IsActive = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Product
                        {
                            ID = Convert.ToInt32(reader["ProductID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            ProductName = reader["ProductName"].ToString(),
                            PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                            SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                            StockAmount = Convert.ToInt32(reader["StockAmount"]),
                            CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "-"
                        });
                    }
                }
            }
            return list;
        }

        public bool Add(Product entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Products (CategoryID, ProductName, PurchasePrice, SalePrice, StockAmount) VALUES (@cat, @name, @pprice, @sprice, @stock)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cat", entity.CategoryID);
                cmd.Parameters.AddWithValue("@name", entity.ProductName);
                cmd.Parameters.AddWithValue("@pprice", entity.PurchasePrice);
                cmd.Parameters.AddWithValue("@sprice", entity.SalePrice);
                cmd.Parameters.AddWithValue("@stock", entity.StockAmount);

                return cmd.ExecuteNonQuery() > 0;
            }
        }   
        public bool Update(Product entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Products SET CategoryID=@cat, ProductName=@name, PurchasePrice=@pprice, SalePrice=@sprice, StockAmount=@stock WHERE ProductID=@id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cat", entity.CategoryID);
                cmd.Parameters.AddWithValue("@name", entity.ProductName);
                cmd.Parameters.AddWithValue("@pprice", entity.PurchasePrice);
                cmd.Parameters.AddWithValue("@sprice", entity.SalePrice);
                cmd.Parameters.AddWithValue("@stock", entity.StockAmount);
                cmd.Parameters.AddWithValue("@id", entity.ID); 

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Delete(int id)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
  
                string sql = "UPDATE Products SET IsActive = 0 WHERE ProductID = @id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public Product GetById(int id) { throw new NotImplementedException(); }
    }
}
