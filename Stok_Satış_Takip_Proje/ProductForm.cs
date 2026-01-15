using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using Domain;
using BLL;

namespace StokTakip.UI
{
    public partial class ProductForm : Form
    {
        ProductManager bll = new ProductManager();
        int secilenUrunID = 0;
        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            ListeleriDoldur();
        }
        void ListeleriDoldur()
        {
            gridUrunler.DataSource = bll.TumUrunleriGetir();
            comboboxKategoriler.DataSource = bll.KategorileriGetir();
            comboboxKategoriler.DisplayMember = "CategoryName";
            comboboxKategoriler.ValueMember = "ID";
            gridUrunler.DataSource = null;
            gridUrunler.DataSource = bll.TumUrunleriGetir();
        }
        private void kaydetButon_Click(object sender, EventArgs e)
        {
            try
            {
                Product yeniUrun = new Product();

                yeniUrun.ProductName = urnAdiTextbox.Text;
                yeniUrun.CategoryID = Convert.ToInt32(comboboxKategoriler.SelectedValue);
                yeniUrun.PurchasePrice = Convert.ToDecimal(alisFiyatiTextbox.Text);
                yeniUrun.SalePrice = Convert.ToDecimal(stsFiyatiTextbox.Text);
                yeniUrun.StockAmount = Convert.ToInt32(stokAdetiTextbox.Text);
                yeniUrun.Barcode = barkodTextbox.Text;
                yeniUrun.CriticalLevel = Convert.ToInt32(kritikSeviyeTextbox.Text);
                
                int kritikDeger;
                if (int.TryParse(kritikSeviyeTextbox.Text, out kritikDeger))
                {
                    yeniUrun.CriticalLevel = kritikDeger;
                }
                else
                {
                    yeniUrun.CriticalLevel = 10;
                }

                if (bll.UrunEkle(yeniUrun))
                {
                    MessageBox.Show("Ürün başarıyla eklendi! ");
                    ListeleriDoldur();
                    Temizle();
                }
                else
                {
                    MessageBox.Show("Ürün eklenemedi! İsim veya Fiyat hatalı olabilir.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message + "\nLütfen sayısal alanlara sadece sayı giriniz.");
            }
        }

        void Temizle()
        {
            urnAdiTextbox.Text = "";
            alisFiyatiTextbox.Text = "";
            stsFiyatiTextbox.Text = "";
            stokAdetiTextbox.Text = "";
            barkodTextbox.Text = "";
            kritikSeviyeTextbox.Text = "";
            if (comboboxKategoriler.Items.Count > 0) comboboxKategoriler.SelectedIndex = 0;
            urnAdiTextbox.Focus();
        }

        private void gridUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = gridUrunler.Rows[e.RowIndex];

                secilenUrunID = Convert.ToInt32(row.Cells["ID"].Value);
                urnAdiTextbox.Text = row.Cells["ProductName"].Value.ToString();
                alisFiyatiTextbox.Text = row.Cells["PurchasePrice"].Value.ToString();
                stsFiyatiTextbox.Text = row.Cells["SalePrice"].Value.ToString();
                stokAdetiTextbox.Text = row.Cells["StockAmount"].Value.ToString();
                barkodTextbox.Text = row.Cells["Barcode"].Value != null ? row.Cells["Barcode"].Value.ToString() : "";
                kritikSeviyeTextbox.Text = row.Cells["CriticalLevel"].Value != null ? row.Cells["CriticalLevel"].Value.ToString() : "10";

                comboboxKategoriler.SelectedValue = row.Cells["CategoryID"].Value;
            }
        }
        void TemizleVeSifirla()
        {
            Temizle();
            secilenUrunID = 0;
        }

        private void guncelleButon_Click(object sender, EventArgs e)
        {
            if (secilenUrunID == 0)
            {
                MessageBox.Show("Lütfen güncellemek istediğiniz ürünü seçiniz.");
                return;
            }

            try
            {
                Product guncelUrun = new Product();
                guncelUrun.ID = secilenUrunID;
                guncelUrun.ProductName = urnAdiTextbox.Text;
                guncelUrun.CategoryID = Convert.ToInt32(comboboxKategoriler.SelectedValue);
                guncelUrun.PurchasePrice = Convert.ToDecimal(alisFiyatiTextbox.Text);
                guncelUrun.SalePrice = Convert.ToDecimal(stsFiyatiTextbox.Text);
                guncelUrun.StockAmount = Convert.ToInt32(stokAdetiTextbox.Text);
                guncelUrun.Barcode = barkodTextbox.Text;
                guncelUrun.CriticalLevel = Convert.ToInt32(kritikSeviyeTextbox.Text);

                if (bll.UrunGuncelle(guncelUrun))
                {
                    MessageBox.Show("Ürün başarıyla güncellendi.");
                    ListeleriDoldur();
                    TemizleVeSifirla();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void silButon_Click(object sender, EventArgs e)
        {

            if (secilenUrunID == 0)
            {
                MessageBox.Show("Lütfen silinecek bir ürün seçin!");
                return;
            }

            DialogResult cevap = MessageBox.Show("Bu ürünü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (cevap == DialogResult.Yes)
            {
                if (bll.UrunSil(secilenUrunID))
                {
                    MessageBox.Show("Ürün  başarıyla silindi. ");
                    ListeleriDoldur();
                    TemizleVeSifirla();
                }
            }
        }

        private void kategoriEklebuton_Click(object sender, EventArgs e)
        {
            Form inputForm = new Form();
            inputForm.Size = new Size(300, 150);
            inputForm.Text = "Yeni Kategori Ekle";
            inputForm.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label() { Left = 20, Top = 20, Text = "Kategori Adı:" };
            TextBox txt = new TextBox() { Left = 20, Top = 50, Width = 240 };
            Button btnOk = new Button() { Text = "Ekle", Left = 180, Top = 80, DialogResult = DialogResult.OK };

            inputForm.Controls.Add(lbl);
            inputForm.Controls.Add(txt);
            inputForm.Controls.Add(btnOk);
            inputForm.AcceptButton = btnOk; // Enter'a basınca eklesin

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                if (!string.IsNullOrWhiteSpace(txt.Text))
                {          
                    CategoryRepository catRepo = new CategoryRepository();
                    Category yeniKat = new Category { CategoryName = txt.Text };
                    catRepo.Add(yeniKat);
                    
                    MessageBox.Show("Kategori eklendi!");
                    ListeleriDoldur();
                
                    comboboxKategoriler.Text = txt.Text;
                }
            }
        }

        private void gridUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {           
            if (gridUrunler.Rows[e.RowIndex].DataBoundItem is Product urun)
            { 
                if (urun.StockAmount <= urun.CriticalLevel)
                {
                    gridUrunler.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.DarkRed;
                    gridUrunler.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
    }
}
    

    

