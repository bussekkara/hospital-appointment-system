namespace HASTANE_PROJE
{
    partial class frmHastaneAdlari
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
            this.grdHastaneAdlari = new System.Windows.Forms.DataGridView();
            this.cmbHastaneAd = new System.Windows.Forms.ComboBox();
            this.cmbHastaneKonumId = new System.Windows.Forms.ComboBox();
            this.txtHastaneId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdHastaneAdlari)).BeginInit();
            this.SuspendLayout();
            // 
            // grdHastaneAdlari
            // 
            this.grdHastaneAdlari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdHastaneAdlari.Location = new System.Drawing.Point(26, 55);
            this.grdHastaneAdlari.Name = "grdHastaneAdlari";
            this.grdHastaneAdlari.RowHeadersWidth = 51;
            this.grdHastaneAdlari.RowTemplate.Height = 24;
            this.grdHastaneAdlari.Size = new System.Drawing.Size(505, 522);
            this.grdHastaneAdlari.TabIndex = 0;
            this.grdHastaneAdlari.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdHastaneAdlari_CellMouseClick);
            // 
            // cmbHastaneAd
            // 
            this.cmbHastaneAd.Font = new System.Drawing.Font("Palatino Linotype", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHastaneAd.FormattingEnabled = true;
            this.cmbHastaneAd.Location = new System.Drawing.Point(1068, 146);
            this.cmbHastaneAd.Name = "cmbHastaneAd";
            this.cmbHastaneAd.Size = new System.Drawing.Size(197, 32);
            this.cmbHastaneAd.TabIndex = 1;
            // 
            // cmbHastaneKonumId
            // 
            this.cmbHastaneKonumId.Font = new System.Drawing.Font("Palatino Linotype", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHastaneKonumId.FormattingEnabled = true;
            this.cmbHastaneKonumId.Location = new System.Drawing.Point(1068, 235);
            this.cmbHastaneKonumId.Name = "cmbHastaneKonumId";
            this.cmbHastaneKonumId.Size = new System.Drawing.Size(197, 32);
            this.cmbHastaneKonumId.TabIndex = 2;
            // 
            // txtHastaneId
            // 
            this.txtHastaneId.Location = new System.Drawing.Point(1114, 581);
            this.txtHastaneId.Name = "txtHastaneId";
            this.txtHastaneId.Size = new System.Drawing.Size(100, 22);
            this.txtHastaneId.TabIndex = 3;
            this.txtHastaneId.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(903, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "Hastane Ad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(886, 240);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 27);
            this.label2.TabIndex = 5;
            this.label2.Text = "Hastane Konum:";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(932, 409);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(150, 39);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1114, 409);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(136, 39);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(932, 480);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(318, 39);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // frmHastaneAdlari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 620);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtHastaneId);
            this.Controls.Add(this.cmbHastaneKonumId);
            this.Controls.Add(this.cmbHastaneAd);
            this.Controls.Add(this.grdHastaneAdlari);
            this.Name = "frmHastaneAdlari";
            this.Text = "FrmHastaneAdlari";
            this.Load += new System.EventHandler(this.FrmHastaneAdlari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdHastaneAdlari)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdHastaneAdlari;
        private System.Windows.Forms.ComboBox cmbHastaneAd;
        private System.Windows.Forms.ComboBox cmbHastaneKonumId;
        private System.Windows.Forms.TextBox txtHastaneId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
    }
}