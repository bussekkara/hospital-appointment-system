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
    public partial class frmUzmanliklar : Form
    {
        public frmUzmanliklar()
        {
            InitializeComponent();
        }
        UzmanliklarService uzmanliklarService = new UzmanliklarService();

        private void frmUzmanliklar_Load(object sender, EventArgs e)
        {
            SelectUzmanlik();
            cmbUzmanlikTur.DataSource = uzmanliklarService.SelectUzmanlik();
            cmbUzmanlikTur.DisplayMember = "uzmanlik_tur";
            cmbUzmanlikTur.ValueMember = "uzmanlik_id";
            cmbUzmanlikTur.Text = " ";
        }
        private void SelectUzmanlik()
        {
            grdUzmanliklar.DataSource = uzmanliklarService.SelectUzmanlik();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            UzmanliklarModel uzmanliklarModel = new UzmanliklarModel();
            uzmanliklarModel.uzmanlik_tur = cmbUzmanlikTur.Text;
            uzmanliklarService.InsertUzmanlik(uzmanliklarModel);
            MessageBox.Show("Uzmanlık Bilgileri Başarıyla Kaydedildi!");
            SelectUzmanlik();
            cmbUzmanlikTur.Text = "";

        }

        private void grdUzmanliklar_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txtUzmanlikId.Text = grdUzmanliklar.CurrentRow.Cells[0].Value.ToString();
            cmbUzmanlikTur.Text = grdUzmanliklar.CurrentRow.Cells[1].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                UzmanliklarModel uzmanliklarModel = new UzmanliklarModel();
                uzmanliklarModel.uzmanlik_id = Convert.ToInt32(txtUzmanlikId.Text);
                uzmanliklarModel.uzmanlik_tur = cmbUzmanlikTur.Text;
                uzmanliklarService.UpdateUzmanlik(uzmanliklarModel);
                MessageBox.Show("Uzmanlık Bilgileri Başarıyla Güncellendi!");
                SelectUzmanlik();
                cmbUzmanlikTur.Text = "";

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
                UzmanliklarModel uzmanliklarModel = new UzmanliklarModel();
                uzmanliklarModel.uzmanlik_id = Convert.ToInt32(txtUzmanlikId.Text);
                uzmanliklarService.DeleteUzmanlik(uzmanliklarModel);
                MessageBox.Show("Uzmanlık Bilgileri Başarıyla Silindi!");
                SelectUzmanlik();
                cmbUzmanlikTur.Text = "";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistemsel Bir Hata Oluştu!! Hata Mesajı:" + ex.Message.ToString());
            }
        }


    }
}
