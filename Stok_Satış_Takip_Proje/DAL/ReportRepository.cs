using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using MySql.Data.MySqlClient;

namespace StokTakip.UI.DAL
{
    public class ReportRepository
    {
        public DataTable GetTransactionHistory()
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
            SELECT * FROM (
                -- 1. KISIM: SATIŞLAR
                SELECT 
                    s.SaleDate as 'Tarih',
                    'SATIŞ' as 'İşlem Türü',
                    c.FullName as 'Kişi/Firma',
                    p.ProductName as 'Ürün',
                    sd.Quantity as 'Adet',
                    (sd.Price * sd.Quantity) as 'Tutar'
                FROM SaleDetails sd
                JOIN Sales s ON sd.SaleID = s.SaleID
                JOIN Products p ON sd.ProductID = p.ProductID
                JOIN Customers c ON s.CustomerID = c.CustomerID

                UNION ALL

                -- 2. KISIM: STOK GİRİŞLERİ
                SELECT 
                    sl.ProcessDate as 'Tarih',
                    sl.ProcessType as 'İşlem Türü',
                    'Toptancı' as 'Kişi/Firma', -- Varsa tedarikçi adı
                    p.ProductName as 'Ürün',
                    sl.Quantity as 'Adet',
                    (p.PurchasePrice * sl.Quantity) * -1 as 'Tutar' -- Gider olduğu için eksi veya maliyet gösterilebilir
                FROM StockLogs sl
                JOIN Products p ON sl.ProductID = p.ProductID
            ) AS Gecmis
            ORDER BY Tarih DESC"; 

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public decimal GetTotalRevenue()
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT SUM(TotalAmount) FROM Sales";
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                var result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                    return Convert.ToDecimal(result);
                return 0;
            }
        }

        public decimal GetTotalProfit()
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT SUM((sd.Price - p.PurchasePrice) * sd.Quantity) 
                    FROM SaleDetails sd
                    JOIN Products p ON sd.ProductID = p.ProductID";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                var result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                    return Convert.ToDecimal(result);
                return 0;
            }
        }
        public decimal GetTotalStockCost()
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT SUM(PurchasePrice * StockAmount) FROM Products WHERE IsActive = 1";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                var result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                    return Convert.ToDecimal(result);
                return 0;
            }
        }
    }
}

