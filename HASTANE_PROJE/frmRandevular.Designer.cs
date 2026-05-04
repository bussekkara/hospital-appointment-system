namespace HASTANE_PROJE
{
    partial class frmRandevular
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
            this.grdRandevular = new System.Windows.Forms.DataGridView();
            this.txtRandevuId = new System.Windows.Forms.TextBox();
            this.cmbHastaId = new System.Windows.Forms.ComboBox();
            this.cmbDoktorId = new System.Windows.Forms.ComboBox();
            this.cmbHastaneId = new System.Windows.Forms.ComboBox();
            this.dtpRandevu = new System.Windows.Forms.DateTimePicker();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbUzmanlik = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grdRandevular)).BeginInit();
            this.SuspendLayout();
            // 
            // grdRandevular
            // 
            this.grdRandevular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdRandevular.Location = new System.Drawing.Point(4, 12);
            this.grdRandevular.Name = "grdRandevular";
            this.grdRandevular.RowHeadersWidth = 51;
            this.grdRandevular.RowTemplate.Height = 24;
            this.grdRandevular.Size = new System.Drawing.Size(982, 603);
            this.grdRandevular.TabIndex = 0;
            this.grdRandevular.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdRandevular_CellMouseClick);
            // 
            // txtRandevuId
            // 
            this.txtRandevuId.Location = new System.Drawing.Point(1190, 580);
            this.txtRandevuId.Name = "txtRandevuId";
            this.txtRandevuId.Size = new System.Drawing.Size(124, 22);
            this.txtRandevuId.TabIndex = 1;
            this.txtRandevuId.Visible = false;
            // 
            // cmbHastaId
            // 
            this.cmbHastaId.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHastaId.FormattingEnabled = true;
            this.cmbHastaId.Location = new System.Drawing.Point(1335, 43);
            this.cmbHastaId.Name = "cmbHastaId";
            this.cmbHastaId.Size = new System.Drawing.Size(224, 35);
            this.cmbHastaId.TabIndex = 2;
            // 
            // cmbDoktorId
            // 
            this.cmbDoktorId.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDoktorId.FormattingEnabled = true;
            this.cmbDoktorId.Location = new System.Drawing.Point(1335, 169);
            this.cmbDoktorId.Name = "cmbDoktorId";
            this.cmbDoktorId.Size = new System.Drawing.Size(224, 35);
            this.cmbDoktorId.TabIndex = 3;
            this.cmbDoktorId.SelectedIndexChanged += new System.EventHandler(this.cmbDoktorId_SelectedIndexChanged);
            // 
            // cmbHastaneId
            // 
            this.cmbHastaneId.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHastaneId.FormattingEnabled = true;
            this.cmbHastaneId.Location = new System.Drawing.Point(1336, 313);
            this.cmbHastaneId.Name = "cmbHastaneId";
            this.cmbHastaneId.Size = new System.Drawing.Size(224, 35);
            this.cmbHastaneId.TabIndex = 4;
            this.cmbHastaneId.SelectedIndexChanged += new System.EventHandler(this.cmbHastaneId_SelectedIndexChanged);
            // 
            // dtpRandevu
            // 
            this.dtpRandevu.CalendarFont = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpRandevu.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpRandevu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpRandevu.Location = new System.Drawing.Point(1335, 244);
            this.dtpRandevu.Name = "dtpRandevu";
            this.dtpRandevu.Size = new System.Drawing.Size(224, 34);
            this.dtpRandevu.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(1265, 395);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(114, 37);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1475, 395);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 37);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(1303, 451);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(233, 39);
            this.btnGuncelle.TabIndex = 8;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(1149, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 27);
            this.label1.TabIndex = 9;
            this.label1.Text = "Hasta Ad:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(1149, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 27);
            this.label2.TabIndex = 10;
            this.label2.Text = "Doktor Adı:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(1149, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 27);
            this.label3.TabIndex = 11;
            this.label3.Text = "Randevu Tarihi:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(1149, 321);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 27);
            this.label4.TabIndex = 12;
            this.label4.Text = "Hastane Adı:";
            // 
            // cmbUzmanlik
            // 
            this.cmbUzmanlik.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbUzmanlik.FormattingEnabled = true;
            this.cmbUzmanlik.Location = new System.Drawing.Point(1336, 102);
            this.cmbUzmanlik.Name = "cmbUzmanlik";
            this.cmbUzmanlik.Size = new System.Drawing.Size(224, 35);
            this.cmbUzmanlik.TabIndex = 13;
            this.cmbUzmanlik.SelectedIndexChanged += new System.EventHandler(this.cmbUzmanlik_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(1149, 110);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 27);
            this.label5.TabIndex = 14;
            this.label5.Text = "Uzmanlık:";
            // 
            // frmRandevular
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1659, 809);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbUzmanlik);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.dtpRandevu);
            this.Controls.Add(this.cmbHastaneId);
            this.Controls.Add(this.cmbDoktorId);
            this.Controls.Add(this.cmbHastaId);
            this.Controls.Add(this.txtRandevuId);
            this.Controls.Add(this.grdRandevular);
            this.Name = "frmRandevular";
            this.Text = "frmRandevular";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmRandevular_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdRandevular)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdRandevular;
        private System.Windows.Forms.TextBox txtRandevuId;
        private System.Windows.Forms.ComboBox cmbHastaId;
        private System.Windows.Forms.ComboBox cmbDoktorId;
        private System.Windows.Forms.ComboBox cmbHastaneId;
        private System.Windows.Forms.DateTimePicker dtpRandevu;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbUzmanlik;
        private System.Windows.Forms.Label label5;
    }
}