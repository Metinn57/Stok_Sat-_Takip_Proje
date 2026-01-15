using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokTakip.Entity
{
        public class User : BaseEntity
   {
      public string Username { get; set; }
      public string Password { get; set; }
      public string Role { get; set; }// Yonetici, Satis, Depo
      public string FullName { get; set; }
   }
   
}
