using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Product : BaseEntity
    {
        public int CategoryID { get; set; }
        public string ProductName { get; set; }
        public decimal PurchasePrice { get; set; } 
        public decimal SalePrice { get; set; }    
        public int StockAmount { get; set; }
        public string Barcode { get; set; }
        public int CriticalLevel { get; set; }

        public string CategoryName { get; set; }
    }
}
