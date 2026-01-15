using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace StokTakip.DAL
{
    public class DbConnectionHelper
    {
        
        private static string connectionString = "Server=172.21.54.253; Database=26_132430017; Uid=26_132430017; Pwd=İnif123.;";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            return conn;
        }
    }
}
