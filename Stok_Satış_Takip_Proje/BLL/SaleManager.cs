using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StokTakip.UI.DAL;
using StokTakip.UI.Domain;

namespace StokTakip.UI.BLL
{
    public class SaleManager
    {
        SaleRepository saleRepo = new SaleRepository();

        public bool SatisiTamamla(Sale satis, List<SaleDetail> sepet)
        {
            if (satis.CustomerID <= 0) return false;
            if (sepet == null || sepet.Count == 0) return false;

            return saleRepo.SatisYap(satis, sepet);
        }
    }
}
