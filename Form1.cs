using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace modul3_103082400037
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void a_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "Jawaban benar";
        }

        private void lblOutput_Click(object sender, EventArgs e)
        {

        }

        private void btnB_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "Jawaban salah";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            lblOutput.Text = "Jawaban salah";
        }
    }
}
