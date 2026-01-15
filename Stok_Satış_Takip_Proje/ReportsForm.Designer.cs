namespace StokTakip.UI
{
    partial class ReportsForm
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
            ciroGrpbox = new GroupBox();
            ciroLabel = new Label();
            karGrpbox = new GroupBox();
            karLabel = new Label();
            stsGrpbox = new GroupBox();
            stsLabel = new Label();
            gridRaporlar = new DataGridView();
            yenileButon = new Button();
            depoGrupbox = new GroupBox();
            depoLabel = new Label();
            ciroGrpbox.SuspendLayout();
            karGrpbox.SuspendLayout();
            stsGrpbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRaporlar).BeginInit();
            depoGrupbox.SuspendLayout();
            SuspendLayout();
            // 
            // ciroGrpbox
            // 
            ciroGrpbox.BackColor = Color.Lime;
            ciroGrpbox.Controls.Add(ciroLabel);
            ciroGrpbox.Location = new Point(12, 31);
            ciroGrpbox.Name = "ciroGrpbox";
            ciroGrpbox.Size = new Size(221, 86);
            ciroGrpbox.TabIndex = 0;
            ciroGrpbox.TabStop = false;
            // 
            // ciroLabel
            // 
            ciroLabel.AutoSize = true;
            ciroLabel.BackColor = Color.Lime;
            ciroLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ciroLabel.ForeColor = Color.White;
            ciroLabel.Location = new Point(16, 23);
            ciroLabel.Name = "ciroLabel";
            ciroLabel.Size = new Size(96, 46);
            ciroLabel.TabIndex = 2;
            ciroLabel.Text = "CİRO";
            // 
            // karGrpbox
            // 
            karGrpbox.BackColor = Color.Blue;
            karGrpbox.Controls.Add(karLabel);
            karGrpbox.Location = new Point(239, 31);
            karGrpbox.Name = "karGrpbox";
            karGrpbox.Size = new Size(198, 86);
            karGrpbox.TabIndex = 1;
            karGrpbox.TabStop = false;
            // 
            // karLabel
            // 
            karLabel.AutoSize = true;
            karLabel.BackColor = Color.Blue;
            karLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            karLabel.ForeColor = Color.White;
            karLabel.Location = new Point(22, 23);
            karLabel.Name = "karLabel";
            karLabel.Size = new Size(82, 46);
            karLabel.TabIndex = 4;
            karLabel.Text = "KAR";
            // 
            // stsGrpbox
            // 
            stsGrpbox.BackColor = Color.Yellow;
            stsGrpbox.Controls.Add(stsLabel);
            stsGrpbox.Location = new Point(647, 31);
            stsGrpbox.Name = "stsGrpbox";
            stsGrpbox.Size = new Size(125, 86);
            stsGrpbox.TabIndex = 1;
            stsGrpbox.TabStop = false;
            // 
            // stsLabel
            // 
            stsLabel.AutoSize = true;
            stsLabel.BackColor = Color.Yellow;
            stsLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            stsLabel.ForeColor = Color.Black;
            stsLabel.Location = new Point(24, 23);
            stsLabel.Name = "stsLabel";
            stsLabel.Size = new Size(179, 46);
            stsLabel.TabIndex = 3;
            stsLabel.Text = "Satış Sayısı";
            // 
            // gridRaporlar
            // 
            gridRaporlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRaporlar.Location = new Point(-2, 146);
            gridRaporlar.Name = "gridRaporlar";
            gridRaporlar.ReadOnly = true;
            gridRaporlar.RowHeadersWidth = 51;
            gridRaporlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRaporlar.Size = new Size(800, 240);
            gridRaporlar.TabIndex = 2;
            // 
            // yenileButon
            // 
            yenileButon.BackColor = Color.Red;
            yenileButon.Location = new Point(336, 392);
            yenileButon.Name = "yenileButon";
            yenileButon.Size = new Size(126, 43);
            yenileButon.TabIndex = 3;
            yenileButon.Text = "Yenile";
            yenileButon.UseVisualStyleBackColor = false;
            yenileButon.Click += yenileButon_Click;
            // 
            // depoGrupbox
            // 
            depoGrupbox.BackColor = Color.FromArgb(192, 64, 0);
            depoGrupbox.Controls.Add(depoLabel);
            depoGrupbox.Location = new Point(443, 31);
            depoGrupbox.Name = "depoGrupbox";
            depoGrupbox.Size = new Size(198, 86);
            depoGrupbox.TabIndex = 5;
            depoGrupbox.TabStop = false;
            // 
            // depoLabel
            // 
            depoLabel.AutoSize = true;
            depoLabel.BackColor = Color.FromArgb(192, 64, 0);
            depoLabel.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 162);
            depoLabel.ForeColor = Color.White;
            depoLabel.Location = new Point(26, 23);
            depoLabel.Name = "depoLabel";
            depoLabel.Size = new Size(106, 46);
            depoLabel.TabIndex = 4;
            depoLabel.Text = "DEPO";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(depoGrupbox);
            Controls.Add(yenileButon);
            Controls.Add(gridRaporlar);
            Controls.Add(karGrpbox);
            Controls.Add(stsGrpbox);
            Controls.Add(ciroGrpbox);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ReportsForm";
            Load += ReportsForm_Load;
            ciroGrpbox.ResumeLayout(false);
            ciroGrpbox.PerformLayout();
            karGrpbox.ResumeLayout(false);
            karGrpbox.PerformLayout();
            stsGrpbox.ResumeLayout(false);
            stsGrpbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridRaporlar).EndInit();
            depoGrupbox.ResumeLayout(false);
            depoGrupbox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox ciroGrpbox;
        private GroupBox karGrpbox;
        private GroupBox stsGrpbox;
        private Label ciroLabel;
        private Label karLabel;
        private Label stsLabel;
        private DataGridView gridRaporlar;
        private Button yenileButon;
        private GroupBox depoGrupbox;
        private Label depoLabel;
    }
}