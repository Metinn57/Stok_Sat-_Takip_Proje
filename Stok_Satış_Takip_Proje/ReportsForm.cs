using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StokTakip.UI.BLL;

namespace StokTakip.UI
{
    public partial class ReportsForm : Form
    {
        ReportManager reportManager = new ReportManager();
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            gridRaporlar.AutoGenerateColumns = true;
            RaporlariGetir();
        }
        void RaporlariGetir()
        {
            gridRaporlar.DataSource = reportManager.IslemGecmisiniGetir();

            decimal ciro = reportManager.CiroGetir();
            decimal kar = reportManager.KarGetir();
            int satisSayisi = gridRaporlar.Rows.Count;
            decimal stokMaliyeti = reportManager.StokMaliyetiGetir();

            ciroLabel.Text = ciro.ToString("C2"); // ₺ formatı
            karLabel.Text = kar.ToString("C2");
            stsLabel.Text = satisSayisi.ToString();
            depoLabel.Text = stokMaliyeti.ToString("C2");

            gridRaporlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void yenileButon_Click(object sender, EventArgs e)
        {
            RaporlariGetir();
        }
    }
}
