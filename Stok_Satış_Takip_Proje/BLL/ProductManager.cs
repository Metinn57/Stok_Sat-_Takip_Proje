using System;
using System.Collections.Generic;
using DAL;
using Domain;

namespace BLL
{
    public class ProductManager
    {
        ProductRepository prodRepo = new ProductRepository();
        CategoryRepository catRepo = new CategoryRepository();

        public List<Product> TumUrunleriGetir()
        {
            return prodRepo.GetAll();
        }

        public List<Category> KategorileriGetir()
        {
            return catRepo.GetAll();
        }

        public bool UrunEkle(Product gelenUrun)
        {
            if (!string.IsNullOrEmpty(gelenUrun.Barcode))
            {
                Product varolanUrun = prodRepo.GetByBarcode(gelenUrun.Barcode);

                if (varolanUrun != null)
                {
                    varolanUrun.StockAmount += gelenUrun.StockAmount;                  
                    varolanUrun.PurchasePrice = gelenUrun.PurchasePrice;
                    varolanUrun.SalePrice = gelenUrun.SalePrice;
                    varolanUrun.CriticalLevel = gelenUrun.CriticalLevel;

                    return prodRepo.Update(varolanUrun);
                }
            }

           
            return prodRepo.Add(gelenUrun);
        }

        
        public bool UrunGuncelle(Product guncelUrun)
        {
            if (guncelUrun.ID <= 0) return false;
            return prodRepo.Update(guncelUrun);
        }
        public bool UrunSil(int id)
        {
            if (id <= 0) return false;
            return prodRepo.Delete(id);
        }
    }
}