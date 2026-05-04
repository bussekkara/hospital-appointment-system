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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void çıkışToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoktorlar doktorlarForm = new frmDoktorlar();
            doktorlarForm.MdiParent = this;
            doktorlarForm.Show();
        }

        private void hastalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHasta hastalarForm=new frmHasta();
            hastalarForm.MdiParent = this;
            hastalarForm.Show();
        }

        private void hastaneAdlarıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHastaneAdlari hastaneadlariForm=new frmHastaneAdlari();
            hastaneadlariForm.MdiParent = this;
            hastaneadlariForm.Show();
        }

        private void konumlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKonumlar konumlarForm=new frmKonumlar();
            konumlarForm.MdiParent = this;
            konumlarForm.Show();
        }

        private void uzmanlıklarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUzmanliklar uzmanliklarForm=new frmUzmanliklar();
            uzmanliklarForm.MdiParent = this;
            uzmanliklarForm.Show();
        }

        private void randevularToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRandevular randevularForm=new frmRandevular();
            randevularForm.MdiParent = this;
            randevularForm.Show();
        }

        private void doktorHastaneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDoktorHastane doktorHastaneForm = new frmDoktorHastane();
            doktorHastaneForm.MdiParent = this;
            doktorHastaneForm.Show();
        }
    }
}
