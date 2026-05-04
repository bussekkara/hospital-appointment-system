using HASTANE_PROJE.Model;
using HASTANE_PROJE.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HASTANE_PROJE
{
    public partial class frmKonumlar : Form
    {
        public frmKonumlar()
        {
            InitializeComponent();
        }
        KonumService konumService = new KonumService();

        private void frmKonumlar_Load(object sender, EventArgs e)
        {
            SelectKonumlar();
            cmbKonumAd.DataSource = konumService.SelectKonumlar();
            cmbKonumAd.DisplayMember = "konum_ad";
            cmbKonumAd.ValueMember = "konum_id";
            cmbKonumAd.Text = "";

        }
        private void SelectKonumlar()
        {
            grdKonumlar.DataSource = konumService.SelectKonumlar();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            KonumModel konumModel = new KonumModel();
            konumModel.konum_ad = cmbKonumAd.Text;
            konumService.InsertKonumlar(konumModel);
            MessageBox.Show("Konum Bilgileri Başarıyla Kaydedildi!");
            SelectKonumlar();
            cmbKonumAd.Text = "";
          

        }

        private void grdKonumlar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtKonumId.Text = grdKonumlar.CurrentRow.Cells[0].Value.ToString();
            cmbKonumAd.Text = grdKonumlar.CurrentRow.Cells[1].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                KonumModel konumModel = new KonumModel();
                konumModel.konum_id = Convert.ToInt32(txtKonumId.Text);
                konumModel.konum_ad = cmbKonumAd.Text;
                konumService.UpdateKonumlar(konumModel);
                MessageBox.Show("Konum Bilgileri Başarıyla Güncellendi!");
                cmbKonumAd.Text = "";
                SelectKonumlar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu!! Hata Mesajı:" + ex.Message.ToString());
            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                KonumModel konumModel = new KonumModel();
                konumModel.konum_id = Convert.ToInt32(txtKonumId.Text);
                konumService.DeleteKonumlar(konumModel);
                MessageBox.Show("Konum Bilgileri Başarıyla Silindi!");
                cmbKonumAd.Text = "";
                SelectKonumlar();

            }
            catch(Exception ex)
            {
                MessageBox.Show("Silme Sırasında Bir Hata Oluştu!! Hata Mesajı:" + ex.Message.ToString());
            }
    }   }
}
