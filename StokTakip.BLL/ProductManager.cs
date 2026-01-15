using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StokTakip.DAL;
using StokTakip.Entity;

namespace StokTakip.BLL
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

        public bool UrunEkle(Product yeniUrun)
        {
            if (string.IsNullOrEmpty(yeniUrun.ProductName) || yeniUrun.SalePrice <= 0)
            {
                return false;
            }
            return prodRepo.Add(yeniUrun);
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
