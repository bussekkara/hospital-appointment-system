namespace HASTANE_PROJE
{
    partial class frmUzmanliklar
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
            this.grdUzmanliklar = new System.Windows.Forms.DataGridView();
            this.txtUzmanlikId = new System.Windows.Forms.TextBox();
            this.cmbUzmanlikTur = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grdUzmanliklar)).BeginInit();
            this.SuspendLayout();
            // 
            // grdUzmanliklar
            // 
            this.grdUzmanliklar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdUzmanliklar.Location = new System.Drawing.Point(161, 56);
            this.grdUzmanliklar.Name = "grdUzmanliklar";
            this.grdUzmanliklar.RowHeadersWidth = 51;
            this.grdUzmanliklar.RowTemplate.Height = 24;
            this.grdUzmanliklar.Size = new System.Drawing.Size(366, 496);
            this.grdUzmanliklar.TabIndex = 0;
            this.grdUzmanliklar.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdUzmanliklar_CellMouseClick);
            // 
            // txtUzmanlikId
            // 
            this.txtUzmanlikId.Location = new System.Drawing.Point(1016, 580);
            this.txtUzmanlikId.Name = "txtUzmanlikId";
            this.txtUzmanlikId.Size = new System.Drawing.Size(200, 22);
            this.txtUzmanlikId.TabIndex = 1;
            this.txtUzmanlikId.Visible = false;
            // 
            // cmbUzmanlikTur
            // 
            this.cmbUzmanlikTur.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbUzmanlikTur.FormattingEnabled = true;
            this.cmbUzmanlikTur.Location = new System.Drawing.Point(908, 161);
            this.cmbUzmanlikTur.Name = "cmbUzmanlikTur";
            this.cmbUzmanlikTur.Size = new System.Drawing.Size(255, 35);
            this.cmbUzmanlikTur.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(693, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 27);
            this.label1.TabIndex = 3;
            this.label1.Text = "Uzmanlık Türü:";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.Location = new System.Drawing.Point(881, 303);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(135, 36);
            this.btnKaydet.TabIndex = 4;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1069, 303);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(135, 36);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Palatino Linotype", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(881, 366);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(323, 36);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // frmUzmanliklar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1256, 641);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbUzmanlikTur);
            this.Controls.Add(this.txtUzmanlikId);
            this.Controls.Add(this.grdUzmanliklar);
            this.Name = "frmUzmanliklar";
            this.Text = "frmUzmanliklar";
            this.Load += new System.EventHandler(this.frmUzmanliklar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdUzmanliklar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdUzmanliklar;
        private System.Windows.Forms.TextBox txtUzmanlikId;
        private System.Windows.Forms.ComboBox cmbUzmanlikTur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
    }
}