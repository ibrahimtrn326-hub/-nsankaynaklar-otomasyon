using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace İnsankaynaklarıotomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            panel1.BackColor = Color.Transparent;
        }

        private void btnPersonel_Click(object sender, EventArgs e)
        {
            FrmPersonel personelFormu = new FrmPersonel();
            personelFormu.ShowDialog();

        }

        private void btnİzin_Click(object sender, EventArgs e)
        {
            FrmIzin izinFormu = new FrmIzin();
            izinFormu.ShowDialog();
        }

        private void btnPerformans_Click(object sender, EventArgs e)
        {
            FrmPerformans performansFormu = new FrmPerformans();
            performansFormu.ShowDialog();
        }

        private void btnBordro_Click(object sender, EventArgs e)
        {
            frmBordro bordroFormu = new frmBordro();
            bordroFormu.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
