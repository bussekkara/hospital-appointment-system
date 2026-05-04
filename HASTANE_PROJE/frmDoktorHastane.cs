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
    public partial class frmDoktorHastane : Form
    {
        public frmDoktorHastane()
        {
            InitializeComponent();
        }
        DoktorHastaneService doktorHastaneService = new DoktorHastaneService();
        DoktorService doktorService = new DoktorService();
        HastaneAdlariService hastaneService = new HastaneAdlariService();
        


        private void frmDoktorHastane_Load(object sender, EventArgs e)
        {
            cmbDoktorAd.DataSource = doktorService.SelectDoktorlar();
            cmbDoktorAd.DisplayMember = "doktor_ad";
            cmbDoktorAd.ValueMember = "doktor_id";
            cmbDoktorAd.Text = " ";

            
            cmbHastane.DataSource = hastaneService.SelectHastane_Adlari();
            cmbHastane.DisplayMember = "hastane_ad";
            cmbHastane.ValueMember = "hastane_id";
            cmbHastane.Text = " ";

            
            SelectDoktorHastane();

        }
        private void SelectDoktorHastane()
        {
            grdDoktorHastane.DataSource = doktorHastaneService.SelectDoktorHastane();
        }

        private void btnAta_Click(object sender, EventArgs e)
        {
            DoktorHastaneModel model = new DoktorHastaneModel();
            model.doktor_ID = Convert.ToInt32(cmbDoktorAd.SelectedValue);
            model.hastane_ID = Convert.ToInt32(cmbHastane.SelectedValue);

            doktorHastaneService.InsertDoktorHastane(model);
            MessageBox.Show("Doktor bu hastaneye atandı!");

            cmbDoktorAd.Text = "";
            cmbHastane.Text = "";

            SelectDoktorHastane();
        }

        private void grdDoktorHastane_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtID.Text = grdDoktorHastane.CurrentRow.Cells["doktorhastane_id"].Value.ToString();
            cmbDoktorAd.Text = grdDoktorHastane.CurrentRow.Cells["doktor_ad"].Value.ToString();
            cmbHastane.Text = grdDoktorHastane.CurrentRow.Cells["hastane_ad"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                DoktorHastaneModel model = new DoktorHastaneModel();
                model.doktorhastane_id = Convert.ToInt32(txtID.Text);
                model.doktor_ID = Convert.ToInt32(cmbDoktorAd.SelectedValue);
                model.hastane_ID = Convert.ToInt32(cmbHastane.SelectedValue);

                doktorHastaneService.UpdateDoktorHastane(model);
                MessageBox.Show("Kayıt başarıyla güncellendi!");

                SelectDoktorHastane();
                cmbDoktorAd.Text = "";
                cmbHastane.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                DoktorHastaneModel model = new DoktorHastaneModel();
                model.doktorhastane_id = Convert.ToInt32(txtID.Text);

                doktorHastaneService.DeleteDoktorHastane(model);
                MessageBox.Show("Kayıt başarıyla silindi!");

                SelectDoktorHastane();
                cmbDoktorAd.Text = "";
                cmbHastane.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata: " + ex.Message);
            }
        }
    }
}
