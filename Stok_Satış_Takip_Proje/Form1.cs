using System;
using System.Windows.Forms;
using DAL; 
using MySql.Data.MySqlClient; 
using BLL;
using Domain;
using StokTakip.UI;

namespace Stok_Satış_Takip_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {

                using (var baglanti = DbConnectionHelper.GetConnection())
                {
                    baglanti.Open();
                    //MessageBox.Show(" Veritabanı bağlantısı başarılı. ");
                    baglanti.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void girisButon_Click(object sender, EventArgs e)
        {
            string kadi = kullaniciAdiTextbox.Text;
            string sifre = sifreTextbox.Text;

            UserManager manager = new UserManager();
            User girisYapanKullanici = manager.Login(kadi, sifre);

            if (girisYapanKullanici != null)
            {
                MainForm anaMenu = new MainForm(girisYapanKullanici);
                anaMenu.Show();
                this.Hide(); 
            }
        }

    }
}
    
