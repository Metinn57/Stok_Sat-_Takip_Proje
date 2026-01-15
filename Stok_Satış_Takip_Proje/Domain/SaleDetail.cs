using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokTakip.UI.Domain
{
    public class SaleDetail
    {
        public int DetailID { get; set; }
        public int SaleID { get; set; }
        public int ProductID { get; set; }
        public decimal Price { get; set; } 
        public int Quantity { get; set; }
    }
}
