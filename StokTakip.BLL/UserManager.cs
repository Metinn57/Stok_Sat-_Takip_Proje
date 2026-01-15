using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StokTakip.DAL;
using StokTakip.Entity;

namespace StokTakip.BLL
{
    public class UserManager
    {
        UserRepository userRepo = new UserRepository();

        // Login İşlemi
        public User Login(string username, string password)
        {
            // İş Kuralı: Şifre veya kullanıcı adı boş olamaz
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            return userRepo.CheckLogin(username, password);
        }
    }
}


