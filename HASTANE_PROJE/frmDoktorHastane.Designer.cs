namespace HASTANE_PROJE
{
    partial class frmDoktorHastane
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
            this.grdDoktorHastane = new System.Windows.Forms.DataGridView();
            this.cmbDoktorAd = new System.Windows.Forms.ComboBox();
            this.cmbHastane = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAta = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.txtID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.grdDoktorHastane)).BeginInit();
            this.SuspendLayout();
            // 
            // grdDoktorHastane
            // 
            this.grdDoktorHastane.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDoktorHastane.Location = new System.Drawing.Point(12, 39);
            this.grdDoktorHastane.Name = "grdDoktorHastane";
            this.grdDoktorHastane.RowHeadersWidth = 51;
            this.grdDoktorHastane.RowTemplate.Height = 24;
            this.grdDoktorHastane.Size = new System.Drawing.Size(827, 544);
            this.grdDoktorHastane.TabIndex = 0;
            this.grdDoktorHastane.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdDoktorHastane_CellMouseClick);
            // 
            // cmbDoktorAd
            // 
            this.cmbDoktorAd.DisplayMember = "doktor_ad";
            this.cmbDoktorAd.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbDoktorAd.FormattingEnabled = true;
            this.cmbDoktorAd.Location = new System.Drawing.Point(1076, 80);
            this.cmbDoktorAd.Name = "cmbDoktorAd";
            this.cmbDoktorAd.Size = new System.Drawing.Size(212, 29);
            this.cmbDoktorAd.TabIndex = 1;
            this.cmbDoktorAd.ValueMember = "doktor_id";
            // 
            // cmbHastane
            // 
            this.cmbHastane.DisplayMember = "hastane_ad";
            this.cmbHastane.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbHastane.FormattingEnabled = true;
            this.cmbHastane.Location = new System.Drawing.Point(1076, 134);
            this.cmbHastane.Name = "cmbHastane";
            this.cmbHastane.Size = new System.Drawing.Size(212, 29);
            this.cmbHastane.TabIndex = 2;
            this.cmbHastane.ValueMember = "hastane_id";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(958, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "Doktor:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(958, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Hastane";
            // 
            // btnAta
            // 
            this.btnAta.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAta.Location = new System.Drawing.Point(908, 276);
            this.btnAta.Name = "btnAta";
            this.btnAta.Size = new System.Drawing.Size(180, 43);
            this.btnAta.TabIndex = 5;
            this.btnAta.Text = "KAYDET";
            this.btnAta.UseVisualStyleBackColor = true;
            this.btnAta.Click += new System.EventHandler(this.btnAta_Click);
            // 
            // btnSil
            // 
            this.btnSil.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.Location = new System.Drawing.Point(1108, 276);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(180, 43);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "SİL";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(962, 364);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(292, 44);
            this.btnGuncelle.TabIndex = 7;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(1108, 521);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(96, 22);
            this.txtID.TabIndex = 8;
            this.txtID.Visible = false;
            // 
            // frmDoktorHastane
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1311, 663);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnAta);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbHastane);
            this.Controls.Add(this.cmbDoktorAd);
            this.Controls.Add(this.grdDoktorHastane);
            this.Name = "frmDoktorHastane";
            this.Text = "frmDoktorHastane";
            this.Load += new System.EventHandler(this.frmDoktorHastane_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDoktorHastane)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView grdDoktorHastane;
        private System.Windows.Forms.ComboBox cmbDoktorAd;
        private System.Windows.Forms.ComboBox cmbHastane;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAta;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.TextBox txtID;
    }
}