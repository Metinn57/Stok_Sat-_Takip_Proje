using System;
using System.Windows.Forms;
using Domain; 

namespace StokTakip.UI
{
    public partial class MainForm : Form
    {
        User _gelenKullanici;

        public MainForm(User kullanici)
        {
            InitializeComponent();
            _gelenKullanici = kullanici;
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Ana Menü - Hoşgeldin {_gelenKullanici.FullName} ({_gelenKullanici.Role})";

            if (_gelenKullanici.Role == "SatisPersoneli" || _gelenKullanici.Role == "Satis")
            {
                urnIslemleriButon.Enabled = false; // Tıklamasını engelledik
                raporlarButon.Enabled = false;      // Görmesini engelledik
            }

            if (_gelenKullanici.Role == "DepoGorevlisi" || _gelenKullanici.Role == "Depo")
            {
                stsIslemleriButon.Enabled = false; // Görmesini engelledik
                raporlarButon.Enabled = false;       // Görmesini engelledik
            }
        }

        private void urnIslemleriButon_Click(object sender, EventArgs e)
        {
            ProductForm urunFormu = new ProductForm();
            urunFormu.ShowDialog();
        }

        private void stsIslemleriButon_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();
            salesForm.ShowDialog();
        }

        private void cikisButon_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void raporlarButon_Click(object sender, EventArgs e)
        {
            ReportsForm raporEkrani = new ReportsForm();
            raporEkrani.ShowDialog();
        }
    }
}