namespace StokTakip.UI
{
    partial class MainForm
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
            urnIslemleriButon = new Button();
            stsIslemleriButon = new Button();
            raporlarButon = new Button();
            cikisButon = new Button();
            SuspendLayout();
            // 
            // urnIslemleriButon
            // 
            urnIslemleriButon.Location = new Point(21, 22);
            urnIslemleriButon.Name = "urnIslemleriButon";
            urnIslemleriButon.Size = new Size(105, 73);
            urnIslemleriButon.TabIndex = 0;
            urnIslemleriButon.Text = "ÜRÜN VE STOK İŞLEMLERİ";
            urnIslemleriButon.UseVisualStyleBackColor = true;
            urnIslemleriButon.Click += urnIslemleriButon_Click;
            // 
            // stsIslemleriButon
            // 
            stsIslemleriButon.Location = new Point(190, 22);
            stsIslemleriButon.Name = "stsIslemleriButon";
            stsIslemleriButon.Size = new Size(105, 73);
            stsIslemleriButon.TabIndex = 1;
            stsIslemleriButon.Text = "SATIŞ EKRANI";
            stsIslemleriButon.UseVisualStyleBackColor = true;
            stsIslemleriButon.Click += stsIslemleriButon_Click;
            // 
            // raporlarButon
            // 
            raporlarButon.Location = new Point(360, 22);
            raporlarButon.Name = "raporlarButon";
            raporlarButon.Size = new Size(105, 73);
            raporlarButon.TabIndex = 2;
            raporlarButon.Text = "RAPORLAR";
            raporlarButon.UseVisualStyleBackColor = true;
            raporlarButon.Click += raporlarButon_Click;
            // 
            // cikisButon
            // 
            cikisButon.Location = new Point(548, 22);
            cikisButon.Name = "cikisButon";
            cikisButon.Size = new Size(105, 73);
            cikisButon.TabIndex = 3;
            cikisButon.Text = "ÇIKIŞ YAP";
            cikisButon.UseVisualStyleBackColor = true;
            cikisButon.Click += cikisButon_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cikisButon;
            ClientSize = new Size(800, 450);
            Controls.Add(cikisButon);
            Controls.Add(raporlarButon);
            Controls.Add(stsIslemleriButon);
            Controls.Add(urnIslemleriButon);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private Button urnIslemleriButon;
        private Button stsIslemleriButon;
        private Button raporlarButon;
        private Button cikisButon;
    }
}