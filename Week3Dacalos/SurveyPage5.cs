using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Week3Dacalos
{
    public partial class SurveyPage5 : Form
    {
        public SurveyPage5()
        {
            InitializeComponent();
        }

        private void SurveyPage5_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SurveyPage6 form2 = new SurveyPage6();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SurveyPage4 form2 = new SurveyPage4();
            form2.Show();
            this.Hide();
        }
    }
}
