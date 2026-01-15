namespace StokTakip.UI
{
    partial class SalesForm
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
            musteriSecLabel = new Label();
            comboboxMusteriler = new ComboBox();
            yeniMusteriButon = new Button();
            barkodLabel = new Label();
            textBoxBarkod = new TextBox();
            adetLabel = new Label();
            numAdet = new NumericUpDown();
            sepeteEkleButon = new Button();
            gridSepet = new DataGridView();
            sepetLabel = new Label();
            gnlTopLabel = new Label();
            satisYapButon = new Button();
            sepettenCıkarButon = new Button();
            ((System.ComponentModel.ISupportInitialize)numAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridSepet).BeginInit();
            SuspendLayout();
            // 
            // musteriSecLabel
            // 
            musteriSecLabel.AutoSize = true;
            musteriSecLabel.Location = new Point(12, 9);
            musteriSecLabel.Name = "musteriSecLabel";
            musteriSecLabel.Size = new Size(85, 20);
            musteriSecLabel.TabIndex = 0;
            musteriSecLabel.Text = "Müşteri Seç";
            // 
            // comboboxMusteriler
            // 
            comboboxMusteriler.FormattingEnabled = true;
            comboboxMusteriler.Location = new Point(12, 32);
            comboboxMusteriler.Name = "comboboxMusteriler";
            comboboxMusteriler.Size = new Size(113, 28);
            comboboxMusteriler.TabIndex = 1;
            // 
            // yeniMusteriButon
            // 
            yeniMusteriButon.Location = new Point(131, 32);
            yeniMusteriButon.Name = "yeniMusteriButon";
            yeniMusteriButon.Size = new Size(30, 30);
            yeniMusteriButon.TabIndex = 2;
            yeniMusteriButon.Text = "+";
            yeniMusteriButon.UseVisualStyleBackColor = true;
            yeniMusteriButon.Click += yeniMusteriButon_Click;
            // 
            // barkodLabel
            // 
            barkodLabel.AutoSize = true;
            barkodLabel.Location = new Point(634, 9);
            barkodLabel.Name = "barkodLabel";
            barkodLabel.Size = new Size(56, 20);
            barkodLabel.TabIndex = 3;
            barkodLabel.Text = "Barkod";
            // 
            // textBoxBarkod
            // 
            textBoxBarkod.Location = new Point(634, 35);
            textBoxBarkod.Name = "textBoxBarkod";
            textBoxBarkod.Size = new Size(109, 27);
            textBoxBarkod.TabIndex = 4;
            textBoxBarkod.KeyDown += textBoxBarkod_KeyDown;
            // 
            // adetLabel
            // 
            adetLabel.AutoSize = true;
            adetLabel.Location = new Point(634, 65);
            adetLabel.Name = "adetLabel";
            adetLabel.Size = new Size(41, 20);
            adetLabel.TabIndex = 5;
            adetLabel.Text = "Adet";
            // 
            // numAdet
            // 
            numAdet.Location = new Point(634, 88);
            numAdet.Name = "numAdet";
            numAdet.Size = new Size(109, 27);
            numAdet.TabIndex = 6;
            numAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // sepeteEkleButon
            // 
            sepeteEkleButon.Location = new Point(641, 121);
            sepeteEkleButon.Name = "sepeteEkleButon";
            sepeteEkleButon.Size = new Size(94, 29);
            sepeteEkleButon.TabIndex = 7;
            sepeteEkleButon.Text = "Sepete Ekle";
            sepeteEkleButon.UseVisualStyleBackColor = true;
            sepeteEkleButon.Click += sepeteEkleButon_Click;
            // 
            // gridSepet
            // 
            gridSepet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSepet.Location = new Point(211, 32);
            gridSepet.Name = "gridSepet";
            gridSepet.ReadOnly = true;
            gridSepet.RowHeadersWidth = 51;
            gridSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSepet.Size = new Size(378, 188);
            gridSepet.TabIndex = 8;
            // 
            // sepetLabel
            // 
            sepetLabel.AutoSize = true;
            sepetLabel.Location = new Point(349, 9);
            sepetLabel.Name = "sepetLabel";
            sepetLabel.Size = new Size(47, 20);
            sepetLabel.TabIndex = 9;
            sepetLabel.Text = "Sepet";
            // 
            // gnlTopLabel
            // 
            gnlTopLabel.AutoSize = true;
            gnlTopLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            gnlTopLabel.Location = new Point(622, 330);
            gnlTopLabel.Name = "gnlTopLabel";
            gnlTopLabel.Size = new Size(77, 41);
            gnlTopLabel.TabIndex = 10;
            gnlTopLabel.Text = "0.00";
            // 
            // satisYapButon
            // 
            satisYapButon.BackColor = Color.FromArgb(0, 192, 0);
            satisYapButon.ForeColor = SystemColors.Window;
            satisYapButon.Location = new Point(581, 374);
            satisYapButon.Name = "satisYapButon";
            satisYapButon.Size = new Size(118, 55);
            satisYapButon.TabIndex = 11;
            satisYapButon.Text = "SATIŞI BİTİR";
            satisYapButon.UseVisualStyleBackColor = false;
            satisYapButon.Click += satisYapButon_Click;
            // 
            // sepettenCıkarButon
            // 
            sepettenCıkarButon.BackColor = Color.Red;
            sepettenCıkarButon.ForeColor = SystemColors.Window;
            sepettenCıkarButon.Location = new Point(705, 374);
            sepettenCıkarButon.Name = "sepettenCıkarButon";
            sepettenCıkarButon.Size = new Size(86, 55);
            sepettenCıkarButon.TabIndex = 12;
            sepettenCıkarButon.Text = "SEPETİ TEMİZLE";
            sepettenCıkarButon.UseVisualStyleBackColor = false;
            sepettenCıkarButon.Click += sepettenCıkarButon_Click;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(sepettenCıkarButon);
            Controls.Add(satisYapButon);
            Controls.Add(gnlTopLabel);
            Controls.Add(sepetLabel);
            Controls.Add(gridSepet);
            Controls.Add(sepeteEkleButon);
            Controls.Add(numAdet);
            Controls.Add(adetLabel);
            Controls.Add(textBoxBarkod);
            Controls.Add(barkodLabel);
            Controls.Add(yeniMusteriButon);
            Controls.Add(comboboxMusteriler);
            Controls.Add(musteriSecLabel);
            Name = "SalesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SalesForm";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)numAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridSepet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label musteriSecLabel;
        private ComboBox comboboxMusteriler;
        private Button yeniMusteriButon;
        private Label barkodLabel;
        private TextBox textBoxBarkod;
        private Label adetLabel;
        private NumericUpDown numAdet;
        private Button sepeteEkleButon;
        private DataGridView gridSepet;
        private Label sepetLabel;
        private Label gnlTopLabel;
        private Button satisYapButon;
        private Button sepettenCıkarButon;
    }
}