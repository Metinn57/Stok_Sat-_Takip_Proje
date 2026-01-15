using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using StokTakip.Entity;

namespace StokTakip.DAL
{
    public class UserRepository : IRepository<User>
    {
        // 1. TÜM KULLANICILARI GETİR (Listeleme Ekranı İçin)
        public List<User> GetAll()
        {
            List<User> users = new List<User>();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE IsActive = 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            ID = Convert.ToInt32(reader["UserID"]),
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),
                            FullName = reader["FullName"].ToString()
                        });
                    }
                }
            }
            return users;
        }

        // 2. KULLANICI EKLEME (Admin Ekranı İçin)
        public bool Add(User entity)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Users (Username, Password, Role, FullName) VALUES (@user, @pass, @role, @name)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", entity.Username);
                cmd.Parameters.AddWithValue("@pass", entity.Password);
                cmd.Parameters.AddWithValue("@role", entity.Role);
                cmd.Parameters.AddWithValue("@name", entity.FullName);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 3. GİRİŞ KONTROLÜ (Login Ekranı İçin - En Önemli Kısım)
        public User CheckLogin(string username, string password)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                // SQL Injection olmasın diye parametreli sorgu kullanıyoruz
                string sql = "SELECT * FROM Users WHERE Username=@user AND Password=@pass AND IsActive=1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            ID = Convert.ToInt32(reader["UserID"]),
                            Username = reader["Username"].ToString(),
                            Role = reader["Role"].ToString(),
                            FullName = reader["FullName"].ToString()
                        };
                    }
                }
            }
            return null; // Kullanıcı bulunamazsa null döner
        }

        public bool Delete(int id) { throw new NotImplementedException(); }
        public User GetById(int id) { throw new NotImplementedException(); }
        public bool Update(User entity) { throw new NotImplementedException(); }

        User IRepository<User>.GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
