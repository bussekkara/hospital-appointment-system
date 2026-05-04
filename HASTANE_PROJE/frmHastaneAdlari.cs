using CedBiletProje.Helpers;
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
    public partial class frmHastaneAdlari : Form
    {
        public frmHastaneAdlari()
        {
            InitializeComponent();
        }
        HastaneAdlariService hastaneAdlariService = new HastaneAdlariService();
        KonumService konumService = new KonumService();

        private void FrmHastaneAdlari_Load(object sender, EventArgs e)
        {
            SelectHastane_Adlari();
            cmbHastaneAd.DataSource = hastaneAdlariService.SelectHastane_Adlari();
            cmbHastaneAd.DisplayMember = "hastane_ad";
            cmbHastaneAd.ValueMember = "hastane_id";
            cmbHastaneAd.Text = "";
            cmbHastaneKonumId.DataSource = konumService.SelectKonumlar();
            cmbHastaneKonumId.DisplayMember = "konum_ad";
            cmbHastaneKonumId.ValueMember = "konum_id";
            cmbHastaneKonumId.Text = "";

        }
        private void SelectHastane_Adlari()
        {
            grdHastaneAdlari.DataSource = hastaneAdlariService.SelectHastane_Adlari();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            HastaneAdlariModel hastaneAdlariModel = new HastaneAdlariModel();
            hastaneAdlariModel.hastane_ad = cmbHastaneAd.Text;
            hastaneAdlariModel.hastane_konum_ID = Convert.ToInt32(cmbHastaneKonumId.SelectedValue);
            hastaneAdlariService.InsertHastane_Adlari(hastaneAdlariModel);
            MessageBox.Show("Hastane Bilgileri Başarıyla Kaydedildi!");
            cmbHastaneAd.Text = "";
            cmbHastaneKonumId.Text = "";
            SelectHastane_Adlari();
        }

        private void grdHastaneAdlari_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtHastaneId.Text=grdHastaneAdlari.CurrentRow.Cells[0].Value.ToString();
            cmbHastaneAd.Text = grdHastaneAdlari.CurrentRow.Cells[1].Value.ToString();
            cmbHastaneKonumId.Text = grdHastaneAdlari.CurrentRow.Cells[2].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                HastaneAdlariModel hastaneAdlariModel = new HastaneAdlariModel();
                hastaneAdlariModel.hastane_id = Convert.ToInt32(txtHastaneId.Text);
                hastaneAdlariModel.hastane_ad = cmbHastaneAd.Text;
                hastaneAdlariModel.hastane_konum_ID = Convert.ToInt32(cmbHastaneKonumId.SelectedValue);
                hastaneAdlariService.UpdateHastane_Adlari(hastaneAdlariModel);
                MessageBox.Show("Hastane Bilgileri Başarıyla Güncellendi!");
                SelectHastane_Adlari();
                cmbHastaneAd.Text = "";
                cmbHastaneKonumId.Text = "";


            }
            catch(Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu!! Hata Mesajı:"+ex.Message.ToString());

            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                HastaneAdlariModel hastaneAdlariModel = new HastaneAdlariModel();
                hastaneAdlariModel.hastane_id = Convert.ToInt32(txtHastaneId.Text);
                hastaneAdlariService.DeleteHastane_Adlari(hastaneAdlariModel);
                MessageBox.Show("Hastane Bilgileri Başarıyla Silindi!");
                SelectHastane_Adlari();
                cmbHastaneAd.Text = "";
                cmbHastaneKonumId.Text = "";
            }
            catch(Exception ex)
            {
                MessageBox.Show("Silme Sırasında Bir Hata Oluştu!! Hata Mesajı:" + ex.Message.ToString());

            }
        }
    }
}
