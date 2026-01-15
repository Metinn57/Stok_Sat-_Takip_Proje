using System;
using System.Collections.Generic;
using System.Linq; // Toplama işlemi için gerekli
using System.Windows.Forms;
using BLL;
using DAL;
using Domain;
using StokTakip.UI.BLL;
using StokTakip.UI.Domain;

namespace StokTakip.UI
{
    public partial class SalesForm : Form
    {
        ProductManager prodManager = new ProductManager();
        CustomerManager custManager = new CustomerManager();
        SaleManager saleManager = new SaleManager();

        List<SaleDetail> sepetListesi = new List<SaleDetail>();

        class SepetGorunum
        {
            public int ProductID { get; set; }
            public string UrunAdi { get; set; }
            public int Adet { get; set; }
            public decimal Fiyat { get; set; }
            public decimal Tutar { get { return Adet * Fiyat; } }
        }

        public SalesForm()
        {
            InitializeComponent();
        }


        void MusterileriYukle()
        {
            comboboxMusteriler.DataSource = custManager.MusterileriGetir();
            comboboxMusteriler.DisplayMember = "FullName";
            comboboxMusteriler.ValueMember = "CustomerID";
            if (comboboxMusteriler.Items.Count > 0)
            {
                comboboxMusteriler.SelectedIndex = 0; 
            }
        }
        private void yeniMusteriButon_Click(object sender, EventArgs e)
        {
            {
                string ad = Microsoft.VisualBasic.Interaction.InputBox("Müşteri Adı Soyadı:", "Hızlı Müşteri Ekle", "");
                string tel = Microsoft.VisualBasic.Interaction.InputBox("Telefonu:", "Hızlı Müşteri Ekle", "");

                if (!string.IsNullOrEmpty(ad))
                {
                    Customer yeniMusteri = new Customer { FullName = ad, Phone = tel, Address = "" };
                    int id = custManager.MusteriEkle(yeniMusteri);

                    if (id > 0)
                    {
                        MessageBox.Show("Müşteri eklendi!");
                        MusterileriYukle();
                        comboboxMusteriler.SelectedValue = id;
                    }
                }
            }
        }

        private void textBoxBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                UrunuSepeteEkle();
            }
        }

        private void sepeteEkleButon_Click(object sender, EventArgs e)
        {
            {
                UrunuSepeteEkle();
            }
        }
        void UrunuSepeteEkle()
        {
            string barkod = textBoxBarkod.Text.Trim();
            if (string.IsNullOrEmpty(barkod)) return;

            ProductRepository tempRepo = new ProductRepository();
            Product urun = tempRepo.GetByBarcode(barkod);

            if (urun != null)
            {

                if (urun.StockAmount < numAdet.Value)
                {
                    MessageBox.Show($"Yetersiz Stok! Elde {urun.StockAmount} adet var.");
                    return;
                }

                SaleDetail detay = new SaleDetail
                {
                    ProductID = urun.ID,
                    Price = urun.SalePrice,
                    Quantity = (int)numAdet.Value
                };

                var sepetteki = sepetListesi.FirstOrDefault(x => x.ProductID == urun.ID);
                if (sepetteki != null)
                {
                    sepetteki.Quantity += detay.Quantity;
                }
                else
                {
                    sepetListesi.Add(detay);
                }


                textBoxBarkod.Text = "";
                numAdet.Value = 1;
                textBoxBarkod.Focus();

                SepetiGuncelle();

            }
            else
            {
                MessageBox.Show("Ürün bulunamadı!");
                textBoxBarkod.SelectAll();
            }
        }
        void SepetiGuncelle()
        {

            var gridListesi = new List<SepetGorunum>();

            ProductRepository tempRepo = new ProductRepository();

            foreach (var item in sepetListesi)
            {
                var p = tempRepo.GetAll().FirstOrDefault(x => x.ID == item.ProductID);
                if (p != null)
                {
                    gridListesi.Add(new SepetGorunum
                    {
                        ProductID = item.ProductID,
                        UrunAdi = p.ProductName,
                        Adet = item.Quantity,
                        Fiyat = item.Price
                    });
                }
            }

            gridSepet.DataSource = null;
            gridSepet.DataSource = gridListesi;

            decimal toplam = gridListesi.Sum(x => x.Tutar);
            gnlTopLabel.Text = toplam.ToString("C2");
        }

        private void sepettenCıkarButon_Click(object sender, EventArgs e)
        {
            if (gridSepet.SelectedRows.Count > 0)
            {
                int seciliUrunID = Convert.ToInt32(gridSepet.SelectedRows[0].Cells["ProductID"].Value);
                var silinecek = sepetListesi.FirstOrDefault(x => x.ProductID == seciliUrunID);
                if (silinecek != null)
                {
                    sepetListesi.Remove(silinecek);
                    SepetiGuncelle();
                }
            }
        }

        private void satisYapButon_Click(object sender, EventArgs e)
        {
            if (comboboxMusteriler.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir müşteri seçin!");
                return;
            }

            if (sepetListesi.Count == 0)
            {
                MessageBox.Show("Sepet boş!");
                return;
            }

            Sale yeniSatis = new Sale();
            yeniSatis.CustomerID = Convert.ToInt32(comboboxMusteriler.SelectedValue);

            yeniSatis.TotalAmount = sepetListesi.Sum(x => x.Price * x.Quantity);
            yeniSatis.SaleDate = DateTime.Now;

            if (saleManager.SatisiTamamla(yeniSatis, sepetListesi))
            {
                MessageBox.Show("Satış Başarıyla Tamamlandı! \nStoklar Güncellendi. 💰");
                sepetListesi.Clear();
                SepetiGuncelle();
            }
            else
            {
                MessageBox.Show("Satış sırasında bir hata oluştu.");
            }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            MusterileriYukle();
        }
    }

}