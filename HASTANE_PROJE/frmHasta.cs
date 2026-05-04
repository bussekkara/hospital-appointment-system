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
using System.Data.SqlClient;

namespace HASTANE_PROJE
{
    public partial class frmHasta : Form
    {
        public frmHasta()
        {
            InitializeComponent();
        }
        HastaService hastaService = new HastaService();

        private void frmHasta_Load(object sender, EventArgs e)
        {
            SelectHastalar();

        }
        private void SelectHastalar()
        {
            grdHastalar.DataSource = hastaService.SelectHastalar();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            HastaModel hastaModel= new HastaModel();
            hastaModel.hasta_ad=txtHastaAd.Text;
            hastaModel.hasta_soyad=txtHastaSoyad.Text;
            hastaModel.hasta_tc=mskTc.Text;
            hastaModel.hasta_dogum_tarih=dtpHastaDogum.Value;
            hastaModel.hasta_tel = mskHastaTel.Text;
            hastaService.InsertHastalar(hastaModel);
            MessageBox.Show("Hasta Bilgileri Başarıyla Kaydedildi!");
            SelectHastalar();
            txtHastaAd.Text = "";
            txtHastaSoyad.Text = "";
            mskTc.Text = "";
            dtpHastaDogum.Text = "";
            mskHastaTel.Text = "";

           

        }

        private void grdHastalar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtHastaId.Text = grdHastalar.CurrentRow.Cells[0].Value.ToString();
            txtHastaAd.Text = grdHastalar.CurrentRow.Cells[1].Value.ToString();
            txtHastaSoyad.Text = grdHastalar.CurrentRow.Cells[2].Value.ToString();
            mskTc.Text = grdHastalar.CurrentRow.Cells[3].Value.ToString();
            dtpHastaDogum.Text = grdHastalar.CurrentRow.Cells[4].Value.ToString();
            mskHastaTel.Text = grdHastalar.CurrentRow.Cells[5].Value.ToString();



        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                HastaModel hastaModel = new HastaModel();
                hastaModel.hasta_id = Convert.ToInt32(txtHastaId.Text);
                hastaModel.hasta_ad = txtHastaAd.Text;
                hastaModel.hasta_soyad = txtHastaSoyad.Text;
                hastaModel.hasta_tc = mskTc.Text;
                hastaModel.hasta_dogum_tarih = dtpHastaDogum.Value;
                hastaModel.hasta_tel = mskHastaTel.Text;
                hastaService.UpdateHastalar(hastaModel);
                MessageBox.Show("Hasta Bilgileri Başarıyla Güncellendi!");
                SelectHastalar();
                txtHastaAd.Text = "";
                txtHastaSoyad.Text = "";
                mskTc.Text = "";
                dtpHastaDogum.Text = "";
                mskHastaTel.Text = "";


            }
            catch(Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu! Hata Mesajı:" + ex.Message.ToString());
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                HastaModel hastaModel = new HastaModel();
                hastaModel.hasta_id= Convert.ToInt32(txtHastaId.Text);
                hastaService.DeleteHastalar(hastaModel);
                MessageBox.Show("Hasta Başarıyla Silindi!");
                SelectHastalar();
                txtHastaAd.Text = "";
                txtHastaSoyad.Text = "";
                mskTc.Text = "";
                dtpHastaDogum.Text = "";
                mskHastaTel.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu! Hata Mesajı:" + ex.Message.ToString());
            }
        }
    }
}
