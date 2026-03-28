using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace form_ekraninda_duzenlemeler_yapma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBaslikDegistir_Click(object sender, EventArgs e)
        {
            string yeniBaslik = textBox1.Text;

            this.Text = yeniBaslik; 
        }

        private void btnFormRenkDegistir_Click(object sender, EventArgs e)
        {
            ColorDialog renk=new ColorDialog();
            if(renk.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = renk.Color;
            }
        }

        private void btnButonRenkDegistir_Click(object sender, EventArgs e)
        {
            ColorDialog renk = new ColorDialog();
            if (renk.ShowDialog() == DialogResult.OK)
            {
              
                btnButonRenkDegistir.BackColor = renk.Color;
                btnFormRenkDegistir.BackColor = renk.Color;
                btnBaslikDegistir.BackColor = renk.Color;
            }
        }
    }
}
