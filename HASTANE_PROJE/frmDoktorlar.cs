using CedBiletProje.Helpers;
using HASTANE_PROJE.Model;
using HASTANE_PROJE.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HASTANE_PROJE
{
    public partial class frmDoktorlar : Form
    {
       
        public frmDoktorlar()
        {
            InitializeComponent();
            
        }
        DoktorService doktorService= new DoktorService();
        UzmanliklarService uzmanliklarService= new UzmanliklarService();
      
        private void frmDoktorlar_Load(object sender, EventArgs e)
        {
            cmbUzmanlik.DataSource = uzmanliklarService.SelectUzmanlik();
            cmbUzmanlik.DisplayMember = "uzmanlik_tur";
            cmbUzmanlik.ValueMember = "uzmanlik_id";
            cmbUzmanlik.Text = " ";

            SelectDoktorlar();

            


        }
        
        private void SelectDoktorlar()
        {
            grdDoktor.DataSource = doktorService.SelectDoktorlar();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            DoktorModel doktorModel=new DoktorModel();
            doktorModel.doktor_ad=txtDoktorAd.Text;
            doktorModel.doktor_soyad=txtDoktorSoyad.Text;
            doktorModel.uzmanlik_ID = Convert.ToInt32(cmbUzmanlik.SelectedValue);
            doktorModel.telefon_no=mskTelNo.Text;
            if(rdmErkek.Checked)
            {
                doktorModel.cinsiyet = true;
            }
            if(rdmKadin.Checked)
            {
                doktorModel.cinsiyet = false;

            }
            doktorService.InsertDoktorlar(doktorModel);
            MessageBox.Show("Doktor Başarıyla Kaydedildi!");
            txtDoktorAd.Text = "";
            txtDoktorSoyad.Text = "";
            cmbUzmanlik.Text = "";
            mskTelNo.Text = "" ;
            rdmErkek.Checked = false;
            rdmKadin.Checked = false;
            SelectDoktorlar();

        }

        private void grdDoktor_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtDoktorId.Text = grdDoktor.CurrentRow.Cells[0].Value.ToString();
            txtDoktorAd.Text = grdDoktor.CurrentRow.Cells[1].Value.ToString();
            txtDoktorSoyad.Text = grdDoktor.CurrentRow.Cells[2].Value.ToString();
            cmbUzmanlik.Text = grdDoktor.CurrentRow.Cells[3].Value.ToString();
            mskTelNo.Text = grdDoktor.CurrentRow.Cells[4].Value.ToString();
            int cinsiyet = Convert.ToInt32(grdDoktor.CurrentRow.Cells[5].Value);
            if(cinsiyet==1)
            {
                rdmErkek.Checked = true;
                rdmKadin.Checked = false;
            }
            else
            {
                rdmKadin.Checked = true;
                rdmErkek.Checked = false;
            }

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                DoktorModel doktorModel = new DoktorModel();
                doktorModel.doktor_id = Convert.ToInt32(txtDoktorId.Text);
                doktorModel.doktor_ad = txtDoktorAd.Text;
                doktorModel.doktor_soyad = txtDoktorSoyad.Text;
                doktorModel.uzmanlik_ID = Convert.ToInt32(cmbUzmanlik.SelectedValue);
                doktorModel.telefon_no = mskTelNo.Text;
                doktorModel.cinsiyet = rdmErkek.Checked ? true : rdmKadin.Checked ? false : false;
                doktorService.UpdateDoktorlar(doktorModel);
                MessageBox.Show("Doktor Bilgileri Başarıyla Güncellendi!");
                SelectDoktorlar();
                txtDoktorAd.Text = "";
                txtDoktorSoyad.Text = "";
                cmbUzmanlik.Text = "";
                mskTelNo.Text = "";
                rdmErkek.Checked = false;
                rdmKadin.Checked = false;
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
                DoktorModel doktorModel = new DoktorModel();
                doktorModel.doktor_id = Convert.ToInt32(txtDoktorId.Text);
                doktorService.DeleteDoktorlar(doktorModel);
                MessageBox.Show("Doktor Başarıyla Silindi!");
                SelectDoktorlar();
                txtDoktorAd.Text = "";
                txtDoktorSoyad.Text = "";
                cmbUzmanlik.Text = "";
                mskTelNo.Text = "";
                rdmErkek.Checked = false;
                rdmKadin.Checked = false;




            }
            catch(Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu! Hata: " + ex.Message.ToString());

            }

        }
    }
}
