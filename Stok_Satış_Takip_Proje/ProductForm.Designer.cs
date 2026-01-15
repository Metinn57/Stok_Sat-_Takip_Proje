namespace StokTakip.UI
{
    partial class ProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            urnYonetimiLabel = new Label();
            comboboxKategoriler = new ComboBox();
            urnAdiLabel = new Label();
            stokAdetLabel = new Label();
            stsFiyatiLabel = new Label();
            lalisFiyatLabel = new Label();
            urnAdiTextbox = new TextBox();
            stokAdetiTextbox = new TextBox();
            stsFiyatiTextbox = new TextBox();
            alisFiyatiTextbox = new TextBox();
            kategorilerLabel = new Label();
            kaydetButon = new Button();
            guncelleButon = new Button();
            silButon = new Button();
            kategoriEklebuton = new Button();
            barkodTextbox = new TextBox();
            barkodLabel = new Label();
            kritikSeviyeTextbox = new TextBox();
            kritikSeviyeLabel = new Label();
            gridUrunler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridUrunler).BeginInit();
            SuspendLayout();
            // 
            // urnYonetimiLabel
            // 
            urnYonetimiLabel.AutoSize = true;
            urnYonetimiLabel.Location = new Point(290, 9);
            urnYonetimiLabel.Name = "urnYonetimiLabel";
            urnYonetimiLabel.Size = new Size(119, 20);
            urnYonetimiLabel.TabIndex = 0;
            urnYonetimiLabel.Text = "ÜRÜN YÖNETİMİ";
            // 
            // comboboxKategoriler
            // 
            comboboxKategoriler.FormattingEnabled = true;
            comboboxKategoriler.Location = new Point(464, 118);
            comboboxKategoriler.Name = "comboboxKategoriler";
            comboboxKategoriler.Size = new Size(151, 28);
            comboboxKategoriler.TabIndex = 2;
            // 
            // urnAdiLabel
            // 
            urnAdiLabel.AutoSize = true;
            urnAdiLabel.Location = new Point(44, 81);
            urnAdiLabel.Name = "urnAdiLabel";
            urnAdiLabel.Size = new Size(67, 20);
            urnAdiLabel.TabIndex = 3;
            urnAdiLabel.Text = "Ürün Adı";
            // 
            // stokAdetLabel
            // 
            stokAdetLabel.AutoSize = true;
            stokAdetLabel.Location = new Point(344, 81);
            stokAdetLabel.Name = "stokAdetLabel";
            stokAdetLabel.Size = new Size(78, 20);
            stokAdetLabel.TabIndex = 4;
            stokAdetLabel.Text = "Stok Adeti";
            // 
            // stsFiyatiLabel
            // 
            stsFiyatiLabel.AutoSize = true;
            stsFiyatiLabel.Location = new Point(259, 81);
            stsFiyatiLabel.Name = "stsFiyatiLabel";
            stsFiyatiLabel.Size = new Size(79, 20);
            stsFiyatiLabel.TabIndex = 5;
            stsFiyatiLabel.Text = "Satış Fiyatı";
            // 
            // lalisFiyatLabel
            // 
            lalisFiyatLabel.AutoSize = true;
            lalisFiyatLabel.Location = new Point(259, 149);
            lalisFiyatLabel.Name = "lalisFiyatLabel";
            lalisFiyatLabel.Size = new Size(72, 20);
            lalisFiyatLabel.TabIndex = 6;
            lalisFiyatLabel.Text = "Alış Fiyatı";
            // 
            // urnAdiTextbox
            // 
            urnAdiTextbox.Location = new Point(44, 118);
            urnAdiTextbox.Name = "urnAdiTextbox";
            urnAdiTextbox.Size = new Size(67, 27);
            urnAdiTextbox.TabIndex = 7;
            // 
            // stokAdetiTextbox
            // 
            stokAdetiTextbox.Location = new Point(344, 118);
            stokAdetiTextbox.Name = "stokAdetiTextbox";
            stokAdetiTextbox.Size = new Size(82, 27);
            stokAdetiTextbox.TabIndex = 8;
            // 
            // stsFiyatiTextbox
            // 
            stsFiyatiTextbox.Location = new Point(259, 119);
            stsFiyatiTextbox.Name = "stsFiyatiTextbox";
            stsFiyatiTextbox.Size = new Size(79, 27);
            stsFiyatiTextbox.TabIndex = 9;
            // 
            // alisFiyatiTextbox
            // 
            alisFiyatiTextbox.Location = new Point(259, 178);
            alisFiyatiTextbox.Name = "alisFiyatiTextbox";
            alisFiyatiTextbox.Size = new Size(79, 27);
            alisFiyatiTextbox.TabIndex = 10;
            // 
            // kategorilerLabel
            // 
            kategorilerLabel.AutoSize = true;
            kategorilerLabel.Location = new Point(464, 81);
            kategorilerLabel.Name = "kategorilerLabel";
            kategorilerLabel.Size = new Size(83, 20);
            kategorilerLabel.TabIndex = 11;
            kategorilerLabel.Text = "Kategoriler";
            // 
            // kaydetButon
            // 
            kaydetButon.BackColor = Color.Lime;
            kaydetButon.ForeColor = Color.White;
            kaydetButon.Location = new Point(669, 72);
            kaydetButon.Name = "kaydetButon";
            kaydetButon.Size = new Size(94, 29);
            kaydetButon.TabIndex = 12;
            kaydetButon.Text = "Kaydet";
            kaydetButon.UseVisualStyleBackColor = false;
            kaydetButon.Click += kaydetButon_Click;
            // 
            // guncelleButon
            // 
            guncelleButon.BackColor = Color.FromArgb(255, 128, 0);
            guncelleButon.ForeColor = Color.White;
            guncelleButon.Location = new Point(669, 161);
            guncelleButon.Name = "guncelleButon";
            guncelleButon.Size = new Size(94, 29);
            guncelleButon.TabIndex = 13;
            guncelleButon.Text = "Güncelle";
            guncelleButon.UseVisualStyleBackColor = false;
            guncelleButon.Click += guncelleButon_Click;
            // 
            // silButon
            // 
            silButon.BackColor = Color.Red;
            silButon.ForeColor = Color.White;
            silButon.Location = new Point(669, 116);
            silButon.Name = "silButon";
            silButon.Size = new Size(94, 29);
            silButon.TabIndex = 14;
            silButon.Text = "Sil";
            silButon.UseVisualStyleBackColor = false;
            silButon.Click += silButon_Click;
            // 
            // kategoriEklebuton
            // 
            kategoriEklebuton.Location = new Point(621, 116);
            kategoriEklebuton.Name = "kategoriEklebuton";
            kategoriEklebuton.Size = new Size(30, 30);
            kategoriEklebuton.TabIndex = 15;
            kategoriEklebuton.Text = "+";
            kategoriEklebuton.UseVisualStyleBackColor = true;
            kategoriEklebuton.Click += kategoriEklebuton_Click;
            // 
            // barkodTextbox
            // 
            barkodTextbox.Location = new Point(148, 118);
            barkodTextbox.Name = "barkodTextbox";
            barkodTextbox.Size = new Size(67, 27);
            barkodTextbox.TabIndex = 16;
            // 
            // barkodLabel
            // 
            barkodLabel.AutoSize = true;
            barkodLabel.Location = new Point(148, 81);
            barkodLabel.Name = "barkodLabel";
            barkodLabel.Size = new Size(56, 20);
            barkodLabel.TabIndex = 17;
            barkodLabel.Text = "Barkod";
            // 
            // kritikSeviyeTextbox
            // 
            kritikSeviyeTextbox.Location = new Point(344, 178);
            kritikSeviyeTextbox.Name = "kritikSeviyeTextbox";
            kritikSeviyeTextbox.Size = new Size(82, 27);
            kritikSeviyeTextbox.TabIndex = 18;
            // 
            // kritikSeviyeLabel
            // 
            kritikSeviyeLabel.AutoSize = true;
            kritikSeviyeLabel.Location = new Point(344, 148);
            kritikSeviyeLabel.Name = "kritikSeviyeLabel";
            kritikSeviyeLabel.Size = new Size(130, 20);
            kritikSeviyeLabel.TabIndex = 19;
            kritikSeviyeLabel.Text = "Kalan Kritik Seviye";
            // 
            // gridUrunler
            // 
            gridUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridUrunler.Dock = DockStyle.Bottom;
            gridUrunler.Location = new Point(0, 271);
            gridUrunler.Name = "gridUrunler";
            gridUrunler.ReadOnly = true;
            gridUrunler.RowHeadersWidth = 51;
            gridUrunler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUrunler.Size = new Size(800, 179);
            gridUrunler.TabIndex = 1;
            gridUrunler.CellClick += gridUrunler_CellClick;
            gridUrunler.CellFormatting += gridUrunler_CellFormatting;
            // 
            // ProductForm
            // 
            AcceptButton = kaydetButon;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(kritikSeviyeLabel);
            Controls.Add(kritikSeviyeTextbox);
            Controls.Add(barkodLabel);
            Controls.Add(barkodTextbox);
            Controls.Add(kategoriEklebuton);
            Controls.Add(silButon);
            Controls.Add(guncelleButon);
            Controls.Add(kaydetButon);
            Controls.Add(kategorilerLabel);
            Controls.Add(alisFiyatiTextbox);
            Controls.Add(stsFiyatiTextbox);
            Controls.Add(stokAdetiTextbox);
            Controls.Add(urnAdiTextbox);
            Controls.Add(lalisFiyatLabel);
            Controls.Add(stsFiyatiLabel);
            Controls.Add(stokAdetLabel);
            Controls.Add(urnAdiLabel);
            Controls.Add(comboboxKategoriler);
            Controls.Add(gridUrunler);
            Controls.Add(urnYonetimiLabel);
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProductForm";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)gridUrunler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label urnYonetimiLabel;
        private ComboBox comboboxKategoriler;
        private Label urnAdiLabel;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label stokAdetLabel;
        private Label stsFiyatiLabel;
        private Label lalisFiyatLabel;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox urnAdiTextbox;
        private TextBox stokAdetiTextbox;
        private TextBox stsFiyatiTextbox;
        private TextBox alisFiyatiTextbox;
        private Label kategorilerLabel;
        private Button kaydetButon;
        private Button guncelleButon;
        private Button silButon;
        private Button kategoriEklebuton;
        private TextBox barkodTextbox;
        private Label barkodLabel;
        private TextBox kritikSeviyeTextbox;
        private Label kritikSeviyeLabel;
        private DataGridView gridUrunler;
    }
}