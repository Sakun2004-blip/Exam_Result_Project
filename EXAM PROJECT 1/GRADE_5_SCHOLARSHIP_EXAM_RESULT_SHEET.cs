using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class FrmGRADE_5_SCHOLARSHIP_EXAM_RESULT_SHEET : Form
    {
        public FrmGRADE_5_SCHOLARSHIP_EXAM_RESULT_SHEET()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Frmexamresults f11= new Frmexamresults();
            f11.Show();
            this.Hide();
        }
    }
}
