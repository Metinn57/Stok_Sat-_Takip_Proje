using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StokTakip.Entity
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }
        
        // ComboBox'ta direkt objeyi gösterince adı yazsın diye bunu eziyoruz (Override)
        public override string ToString()
        {
            return CategoryName;
        }
    }
}
