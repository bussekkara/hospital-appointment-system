namespace HASTANE_PROJE
{
    partial class frmDoktorlar
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.rdmKadin = new System.Windows.Forms.RadioButton();
            this.rdmErkek = new System.Windows.Forms.RadioButton();
            this.mskTelNo = new System.Windows.Forms.MaskedTextBox();
            this.cmbUzmanlik = new System.Windows.Forms.ComboBox();
            this.txtDoktorSoyad = new System.Windows.Forms.TextBox();
            this.txtDoktorAd = new System.Windows.Forms.TextBox();
            this.grdDoktor = new System.Windows.Forms.DataGridView();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.txtDoktorId = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.grdDoktor)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(950, 380);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 27);
            this.label5.TabIndex = 29;
            this.label5.Text = "Cinsiyet";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(950, 302);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(117, 27);
            this.label4.TabIndex = 28;
            this.label4.Text = "Telefon No:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(950, 214);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 27);
            this.label3.TabIndex = 27;
            this.label3.Text = "Uzmanlık:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(950, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 27);
            this.label2.TabIndex = 26;
            this.label2.Text = "Doktor Soyad:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(950, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 27);
            this.label1.TabIndex = 25;
            this.label1.Text = "Doktor Ad:";
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1179, 425);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(120, 33);
            this.btnSil.TabIndex = 24;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(1011, 425);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(145, 33);
            this.btnKaydet.TabIndex = 23;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // rdmKadin
            // 
            this.rdmKadin.AutoSize = true;
            this.rdmKadin.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmKadin.Location = new System.Drawing.Point(1195, 378);
            this.rdmKadin.Name = "rdmKadin";
            this.rdmKadin.Size = new System.Drawing.Size(87, 31);
            this.rdmKadin.TabIndex = 22;
            this.rdmKadin.TabStop = true;
            this.rdmKadin.Text = "Kadın";
            this.rdmKadin.UseVisualStyleBackColor = true;
            // 
            // rdmErkek
            // 
            this.rdmErkek.AutoSize = true;
            this.rdmErkek.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rdmErkek.Location = new System.Drawing.Point(1095, 378);
            this.rdmErkek.Name = "rdmErkek";
            this.rdmErkek.Size = new System.Drawing.Size(85, 31);
            this.rdmErkek.TabIndex = 21;
            this.rdmErkek.TabStop = true;
            this.rdmErkek.Text = "Erkek";
            this.rdmErkek.UseVisualStyleBackColor = true;
            // 
            // mskTelNo
            // 
            this.mskTelNo.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.mskTelNo.Location = new System.Drawing.Point(1117, 295);
            this.mskTelNo.Mask = "00000000000";
            this.mskTelNo.Name = "mskTelNo";
            this.mskTelNo.Size = new System.Drawing.Size(165, 34);
            this.mskTelNo.TabIndex = 20;
            // 
            // cmbUzmanlik
            // 
            this.cmbUzmanlik.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbUzmanlik.FormattingEnabled = true;
            this.cmbUzmanlik.Location = new System.Drawing.Point(1117, 206);
            this.cmbUzmanlik.Name = "cmbUzmanlik";
            this.cmbUzmanlik.Size = new System.Drawing.Size(165, 35);
            this.cmbUzmanlik.TabIndex = 19;
            // 
            // txtDoktorSoyad
            // 
            this.txtDoktorSoyad.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDoktorSoyad.Location = new System.Drawing.Point(1117, 129);
            this.txtDoktorSoyad.Name = "txtDoktorSoyad";
            this.txtDoktorSoyad.Size = new System.Drawing.Size(159, 34);
            this.txtDoktorSoyad.TabIndex = 18;
            // 
            // txtDoktorAd
            // 
            this.txtDoktorAd.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDoktorAd.Location = new System.Drawing.Point(1123, 58);
            this.txtDoktorAd.Name = "txtDoktorAd";
            this.txtDoktorAd.Size = new System.Drawing.Size(159, 34);
            this.txtDoktorAd.TabIndex = 17;
            // 
            // grdDoktor
            // 
            this.grdDoktor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDoktor.Location = new System.Drawing.Point(51, 20);
            this.grdDoktor.Name = "grdDoktor";
            this.grdDoktor.RowHeadersWidth = 51;
            this.grdDoktor.RowTemplate.Height = 24;
            this.grdDoktor.Size = new System.Drawing.Size(744, 481);
            this.grdDoktor.TabIndex = 16;
            this.grdDoktor.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdDoktor_CellMouseClick);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1011, 482);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(288, 43);
            this.btnGuncelle.TabIndex = 30;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // txtDoktorId
            // 
            this.txtDoktorId.Location = new System.Drawing.Point(1116, 543);
            this.txtDoktorId.Name = "txtDoktorId";
            this.txtDoktorId.Size = new System.Drawing.Size(100, 22);
            this.txtDoktorId.TabIndex = 31;
            this.txtDoktorId.Visible = false;
            // 
            // frmDoktorlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 560);
            this.Controls.Add(this.txtDoktorId);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.rdmKadin);
            this.Controls.Add(this.rdmErkek);
            this.Controls.Add(this.mskTelNo);
            this.Controls.Add(this.cmbUzmanlik);
            this.Controls.Add(this.txtDoktorSoyad);
            this.Controls.Add(this.txtDoktorAd);
            this.Controls.Add(this.grdDoktor);
            this.Name = "frmDoktorlar";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmDoktorlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDoktor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.RadioButton rdmKadin;
        private System.Windows.Forms.RadioButton rdmErkek;
        private System.Windows.Forms.MaskedTextBox mskTelNo;
        private System.Windows.Forms.ComboBox cmbUzmanlik;
        private System.Windows.Forms.TextBox txtDoktorSoyad;
        private System.Windows.Forms.TextBox txtDoktorAd;
        private System.Windows.Forms.DataGridView grdDoktor;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.TextBox txtDoktorId;
    }
}

