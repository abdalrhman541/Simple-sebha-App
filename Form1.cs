using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _9_sepha
{
    public partial class Form1 : Form
    {
        int textChange = 33;
        int n = 0;

        private void resetForm()
        {
            progressBar1.Value = 0;
            progressBar1.Maximum = 100;
            progressBar1.Minimum = 0;
            textChange = 33;
            n = 0;
            button1.Enabled = true;
            lbl_percentage.Text = (((float)progressBar1.Value / progressBar1.Maximum) * 100) + "%";
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            progressBar1.Value += 1;
            textChange--;


            lbl_percentage.Text = (((float)progressBar1.Value / progressBar1.Maximum) * 100) + "%";

                

                
                if(textChange == 0)
                {
                if (n == 0)
                    button1.Text = "الحمدلله";
                else if (n == 1)
                    button1.Text = "ااالله أكبر";
                else
                {
                    MessageBox.Show("لا إله إلا الله وحده لا شريك له له الملك و الحمد و هو على كل شئ قدير", "final", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                    button1.Enabled = false;
                    progressBar1.Value += 1;
                    lbl_percentage.Text = (((float)progressBar1.Value / progressBar1.Maximum) * 100) + "%";
                }
                    textChange = 33;
                    n++;
                }


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            resetForm();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            resetForm();
        }
    }
}
