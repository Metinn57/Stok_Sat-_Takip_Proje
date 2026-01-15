using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StokTakip.UI.DAL;
using StokTakip.UI.Domain;

namespace StokTakip.UI.BLL
{
    public class CustomerManager
    {
        CustomerRepository custRepo = new CustomerRepository();

        public List<Customer> MusterileriGetir()
        {
            return custRepo.GetAll();
        }

        public int MusteriEkle(Customer c)
        {
            if (string.IsNullOrEmpty(c.FullName)) return 0;
            return custRepo.Add(c);
        }
        public bool MusteriGuncelle(Customer c) 
        {
            return custRepo.Update(c); 
        }
        public bool MusteriSil(int id)
        {
            return custRepo.Delete(id); 
        }
        public List<Customer> SilinenleriGetir() 
        {
            return custRepo.GetDeletedCustomers();
        }
        public bool MusteriGeriYukle(int id)
        { 
            return custRepo.Restore(id);
        }
    }
}
