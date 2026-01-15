namespace Stok_Satış_Takip_Proje
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            girisButon = new Button();
            sifreTextbox = new TextBox();
            kullaniciAdiTextbox = new TextBox();
            sifreLabel = new Label();
            kullaniciAdiLabel = new Label();
            SuspendLayout();
            // 
            // girisButon
            // 
            girisButon.Location = new Point(296, 258);
            girisButon.Name = "girisButon";
            girisButon.Size = new Size(111, 29);
            girisButon.TabIndex = 0;
            girisButon.Text = "Giriş Yap";
            girisButon.UseVisualStyleBackColor = true;
            girisButon.Click += girisButon_Click;
            // 
            // sifreTextbox
            // 
            sifreTextbox.Location = new Point(296, 225);
            sifreTextbox.Name = "sifreTextbox";
            sifreTextbox.PasswordChar = '*';
            sifreTextbox.Size = new Size(111, 27);
            sifreTextbox.TabIndex = 1;
            // 
            // kullaniciAdiTextbox
            // 
            kullaniciAdiTextbox.Location = new Point(296, 167);
            kullaniciAdiTextbox.Name = "kullaniciAdiTextbox";
            kullaniciAdiTextbox.Size = new Size(111, 27);
            kullaniciAdiTextbox.TabIndex = 2;
            // 
            // sifreLabel
            // 
            sifreLabel.AutoSize = true;
            sifreLabel.Location = new Point(296, 202);
            sifreLabel.Name = "sifreLabel";
            sifreLabel.Size = new Size(39, 20);
            sifreLabel.TabIndex = 3;
            sifreLabel.Text = "Şifre";
            // 
            // kullaniciAdiLabel
            // 
            kullaniciAdiLabel.AutoSize = true;
            kullaniciAdiLabel.Location = new Point(296, 135);
            kullaniciAdiLabel.Name = "kullaniciAdiLabel";
            kullaniciAdiLabel.Size = new Size(92, 20);
            kullaniciAdiLabel.TabIndex = 4;
            kullaniciAdiLabel.Text = "Kullanıcı Adı";
            // 
            // Form1
            // 
            AcceptButton = girisButon;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(kullaniciAdiLabel);
            Controls.Add(sifreLabel);
            Controls.Add(kullaniciAdiTextbox);
            Controls.Add(sifreTextbox);
            Controls.Add(girisButon);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kullanıcı Girişi";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button girisButon;
        private TextBox sifreTextbox;
        private TextBox kullaniciAdiTextbox;
        private Label sifreLabel;
        private Label kullaniciAdiLabel;
    }
}
