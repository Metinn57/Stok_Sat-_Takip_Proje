using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Domain;

namespace DAL
{
    public class ProductRepository : IRepository<Product>
    {
      
        public List<Product> GetAll()
        {
            List<Product> list = new List<Product>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string sql = "SELECT p.*, c.CategoryName FROM Products p " + "LEFT JOIN Categories c ON p.CategoryID = c.CategoryID " + "WHERE p.IsActive = 1";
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
                            CategoryName = reader["CategoryName"] != DBNull.Value ? reader["CategoryName"].ToString() : "-",
                            Barcode = reader["Barcode"] != DBNull.Value ? reader["Barcode"].ToString() : "",
                            CriticalLevel = reader["CriticalLevel"] != DBNull.Value ? Convert.ToInt32(reader["CriticalLevel"]) : 10,
                            IsActive = true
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
                string sql = "INSERT INTO Products (CategoryID, ProductName, Barcode, PurchasePrice, SalePrice, StockAmount, CriticalLevel, IsActive) " +
                     "VALUES (@cat, @name, @bar, @pprice, @sprice, @stock, @crit, 1)";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cat", entity.CategoryID);
                cmd.Parameters.AddWithValue("@name", entity.ProductName);
                cmd.Parameters.AddWithValue("@pprice", entity.PurchasePrice);
                cmd.Parameters.AddWithValue("@sprice", entity.SalePrice);
                cmd.Parameters.AddWithValue("@stock", entity.StockAmount);
                cmd.Parameters.AddWithValue("@bar", entity.Barcode);
                cmd.Parameters.AddWithValue("@crit", entity.CriticalLevel);
                cmd.ExecuteNonQuery();
                long yeniUrunID = cmd.LastInsertedId; 

                string logSql = "INSERT INTO StockLogs (ProductID, ProcessType, Quantity, ProcessDate) VALUES (@pid, 'Stok Girişi', @qty, @date)";
                MySqlCommand cmdLog = new MySqlCommand(logSql, conn);
                cmdLog.Parameters.AddWithValue("@pid", yeniUrunID);
                cmdLog.Parameters.AddWithValue("@qty", entity.StockAmount);
                cmdLog.Parameters.AddWithValue("@date", DateTime.Now);
                cmdLog.ExecuteNonQuery();
                return true;
            }
        }   
        public bool Update(Product entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Products SET CategoryID=@cat, ProductName=@name, Barcode=@bar, " +
                      "PurchasePrice=@pprice, SalePrice=@sprice, StockAmount=@stock, CriticalLevel=@crit " +
                      "WHERE ProductID=@id";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cat", entity.CategoryID);
                cmd.Parameters.AddWithValue("@name", entity.ProductName);
                cmd.Parameters.AddWithValue("@pprice", entity.PurchasePrice);
                cmd.Parameters.AddWithValue("@sprice", entity.SalePrice);
                cmd.Parameters.AddWithValue("@stock", entity.StockAmount);
                cmd.Parameters.AddWithValue("@id", entity.ID);
                cmd.Parameters.AddWithValue("@bar", entity.Barcode);
                cmd.Parameters.AddWithValue("@crit", entity.CriticalLevel);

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
        public Product GetByBarcode(string barcode)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Products WHERE Barcode = @bar AND IsActive = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@bar", barcode);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            ID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["ProductName"].ToString(),
                            StockAmount = Convert.ToInt32(reader["StockAmount"]),
                            CriticalLevel = reader["CriticalLevel"] != DBNull.Value ? Convert.ToInt32(reader["CriticalLevel"]) : 0,
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            PurchasePrice = Convert.ToDecimal(reader["PurchasePrice"]),
                            SalePrice = Convert.ToDecimal(reader["SalePrice"]),
                            Barcode = reader["Barcode"].ToString()
                        };
                    }
                }
            }
            return null; 
        }
    }

}
