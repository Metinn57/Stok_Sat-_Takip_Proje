using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Domain;

namespace BLL
{
    public class UserManager
    {
        UserRepository userRepo = new UserRepository();

      
        public User Login(string username, string password)
        {
            
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            return userRepo.CheckLogin(username, password);
        }
    }
}


