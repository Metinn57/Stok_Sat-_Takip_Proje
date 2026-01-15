using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokTakip.Entity
{
    public class Product : BaseEntity
    {
        public int CategoryID { get; set; }
        public string ProductName { get; set; }
        public decimal PurchasePrice { get; set; } // Alış Fiyatı
        public decimal SalePrice { get; set; }     // Satış Fiyatı
        public int StockAmount { get; set; }

        // Listede Kategori Adını göstermek için (Veritabanında yok ama kodda lazım)
        public string CategoryName { get; set; }
    }
}
