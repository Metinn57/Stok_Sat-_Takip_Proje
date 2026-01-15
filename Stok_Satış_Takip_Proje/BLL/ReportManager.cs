using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StokTakip.UI.DAL;

namespace StokTakip.UI.BLL
{
    public class ReportManager
    {
        ReportRepository repo = new ReportRepository();

        public DataTable SatisGecmisiniGetir()
        {
           return repo.GetTransactionHistory();
        }

        public decimal CiroGetir()
        {
            return repo.GetTotalRevenue();
        }

        public decimal KarGetir()
        {
            return repo.GetTotalProfit();
        }
        public decimal StokMaliyetiGetir()
        {
            return repo.GetTotalStockCost();
        }
        public DataTable IslemGecmisiniGetir()
        {
            return repo.GetTransactionHistory(); 
        }
    }
}
