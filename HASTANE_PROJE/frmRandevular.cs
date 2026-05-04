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
    public partial class frmRandevular : Form
    {
        public frmRandevular()
        {
            InitializeComponent();
        }
        RandevularService randevularService = new RandevularService();
        DoktorService doktorService = new DoktorService();
        HastaService hastaService = new HastaService();
        HastaneAdlariService hastaneAdlariService = new HastaneAdlariService();
        DoktorHastaneService doktorHastaneService = new DoktorHastaneService();
        UzmanliklarService uzmanliklarService = new UzmanliklarService();




        private void frmRandevular_Load(object sender, EventArgs e)
        {
            SelectRandevular();
            cmbHastaId.DataSource = hastaService.SelectHastalar();
            cmbHastaId.DisplayMember = "hasta_ad";
            cmbHastaId.ValueMember = "hasta_id";
         
            cmbHastaId.Text = "";
            cmbDoktorId.DataSource = doktorService.SelectDoktorlar();
            cmbDoktorId.DisplayMember = "doktor_ad";
            cmbDoktorId.ValueMember = "doktor_id";
           
            cmbDoktorId.Text = "";
            cmbHastaneId.DataSource=hastaneAdlariService.SelectHastane_Adlari();
            cmbHastaneId.DisplayMember = "hastane_ad";
            cmbHastaneId.ValueMember = "hastane_id";
            
            cmbHastaneId.Text = "";
            cmbUzmanlik.DataSource = uzmanliklarService.SelectUzmanlik();
            cmbUzmanlik.DisplayMember = "uzmanlik_tur";   
            cmbUzmanlik.ValueMember = "uzmanlik_id";
           
            cmbUzmanlik.Text = "";
            dtpRandevu.Format = DateTimePickerFormat.Custom;
            dtpRandevu.CustomFormat = "dd.MM.yyyy HH:mm";
            
            dtpRandevu.ShowUpDown = true;




        }
       


        private void SelectRandevular()
        {
            grdRandevular.DataSource = randevularService.SelectRandevular();
        }
        private void FormuTemizle()
        {
            cmbDoktorId.SelectedIndex = -1;
            cmbHastaneId.SelectedIndex = -1;
            cmbUzmanlik.SelectedIndex = -1;

    
            dtpRandevu.Value = DateTime.Now;

            
            cmbHastaId.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            RandevularModel randevularModel= new RandevularModel();
            randevularModel.hasta_ID = Convert.ToInt32(cmbHastaId.SelectedValue);
            randevularModel.doktor_ID= Convert.ToInt32(cmbDoktorId.SelectedValue);
            randevularModel.randevu_tarih_saat = dtpRandevu.Value;
            randevularModel.hastane_ID= Convert.ToInt32(cmbHastaneId.SelectedValue);
            randevularService.InsertRandevular(randevularModel);
            MessageBox.Show("Randevu Bilgileri Başarıyla Kaydedildi!");
            SelectRandevular();
            cmbHastaId.SelectedIndex = -1;
            cmbDoktorId.SelectedIndex = -1;
            cmbUzmanlik.SelectedIndex = -1;
            cmbHastaneId.SelectedIndex = -1;
            dtpRandevu.CustomFormat = " ";
            
            FormuTemizle();



        }

        private void grdRandevular_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtRandevuId.Text=grdRandevular.CurrentRow.Cells[0].Value.ToString();
            cmbHastaId.Text = grdRandevular.CurrentRow.Cells[1].Value.ToString();
            cmbDoktorId.Text = grdRandevular.CurrentRow.Cells[2].Value.ToString();
            cmbUzmanlik.Text = grdRandevular.CurrentRow.Cells[3].Value.ToString();
            cmbHastaneId.Text = grdRandevular.CurrentRow.Cells[4].Value.ToString();
          


            var cellValue = grdRandevular.CurrentRow.Cells["randevu_tarih_saat"].Value;

            if (cellValue != null && DateTime.TryParse(cellValue.ToString(), out DateTime tarih))
            {
                dtpRandevu.Value = tarih;
            }
            else
            {
                dtpRandevu.Value = DateTime.Now; 
            }

            
        }
        

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                RandevularModel randevularModel = new RandevularModel();
                randevularModel.randevu_id = Convert.ToInt32(txtRandevuId.Text);
                randevularModel.hasta_ID = Convert.ToInt32(cmbHastaId.SelectedValue);
                randevularModel.doktor_ID = Convert.ToInt32(cmbDoktorId.SelectedValue);
                randevularModel.randevu_tarih_saat = dtpRandevu.Value;
                randevularModel.hastane_ID = Convert.ToInt32(cmbHastaneId.SelectedValue);
                randevularService.UpdateRandevular(randevularModel);
                MessageBox.Show("Randevu Bilgileri Başarıyla Güncellendi!");
                SelectRandevular();
                FormuTemizle();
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
                RandevularModel randevularModel = new RandevularModel();
                randevularModel.randevu_id = Convert.ToInt32(txtRandevuId.Text);
                randevularService.DeleteRandevular(randevularModel);
                MessageBox.Show("Randevu Bilgileri Başarıyla Silindi!");
                SelectRandevular();
                cmbHastaId.SelectedIndex = -1;
                cmbDoktorId.SelectedIndex = -1;
                cmbHastaneId.SelectedIndex = -1;
                cmbUzmanlik.SelectedIndex = -1;
                dtpRandevu.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu!! Hata Mesajı:" + ex.Message.ToString());
            }

        }

        private void cmbDoktorId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDoktorId.SelectedValue != null &&
       int.TryParse(cmbDoktorId.SelectedValue.ToString(), out int doktorId))
            {
                cmbHastaneId.DataSource = doktorHastaneService.GetHastanelerByDoktor(doktorId);
                cmbHastaneId.DisplayMember = "hastane_ad";
                cmbHastaneId.ValueMember = "hastane_id";
            }

        }

        private void cmbUzmanlik_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUzmanlik.SelectedValue == null)
                return;

            if (int.TryParse(cmbUzmanlik.SelectedValue.ToString(), out int uzmanlikId))
            {
                cmbHastaneId.DataSource = doktorHastaneService.GetHastanelerByUzmanlik(uzmanlikId);
                cmbHastaneId.DisplayMember = "hastane_ad";
                cmbHastaneId.ValueMember = "hastane_id";
                cmbHastaneId.Text = "";
            }

        }

        private void cmbHastaneId_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbUzmanlik.SelectedValue?.ToString(), out int uzmanlikId) &&
        int.TryParse(cmbHastaneId.SelectedValue?.ToString(), out int hastaneId))
            {
                cmbDoktorId.DataSource = doktorHastaneService.GetDoktorByUzmanlikVeHastane(uzmanlikId, hastaneId);
                cmbDoktorId.DisplayMember = "doktor_ad";
                cmbDoktorId.ValueMember = "doktor_id";
                cmbDoktorId.Text = "";
            }
        }
    }
}
