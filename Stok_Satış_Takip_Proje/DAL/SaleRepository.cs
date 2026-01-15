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
    public class SaleRepository
    {

        public bool SatisYap(Sale satis, List<SaleDetail> sepet)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string sqlSale = "INSERT INTO Sales (CustomerID, TotalAmount, SaleDate, UserID) VALUES (@custId, @total, @date, 1); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdSale = new MySqlCommand(sqlSale, conn, trans);
                    cmdSale.Parameters.AddWithValue("@custId", satis.CustomerID);
                    cmdSale.Parameters.AddWithValue("@total", satis.TotalAmount);
                    cmdSale.Parameters.AddWithValue("@date", DateTime.Now);

                    int yeniSatisID = Convert.ToInt32(cmdSale.ExecuteScalar());

                    foreach (var item in sepet)
                    {
                        string sqlDetail = "INSERT INTO SaleDetails (SaleID, ProductID, Price, Quantity) VALUES (@sid, @pid, @price, @qty)";
                        MySqlCommand cmdDetail = new MySqlCommand(sqlDetail, conn, trans);
                        cmdDetail.Parameters.AddWithValue("@sid", yeniSatisID);
                        cmdDetail.Parameters.AddWithValue("@pid", item.ProductID);
                        cmdDetail.Parameters.AddWithValue("@price", item.Price);
                        cmdDetail.Parameters.AddWithValue("@qty", item.Quantity);
                        cmdDetail.ExecuteNonQuery();

                        string sqlStock = "UPDATE Products SET StockAmount = StockAmount - @qty WHERE ProductID = @pid";
                        MySqlCommand cmdStock = new MySqlCommand(sqlStock, conn, trans);
                        cmdStock.Parameters.AddWithValue("@qty", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@pid", item.ProductID);
                        cmdStock.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    System.Windows.Forms.MessageBox.Show("Hata Detayı: " + ex.ToString());
                    return false;
                }
            }
        }
    }
}
