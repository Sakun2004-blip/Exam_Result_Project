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
    public partial class Frmuserchoose : Form
    {
        public Frmuserchoose()
        {
            InitializeComponent();
        }

        private void btnregisterrecorrection_Click(object sender, EventArgs e)
        {
            Frmrecorrectionregister f6 = new Frmrecorrectionregister();
            f6.Show();
            this.Hide();
        }

        private void btnshowyourresult_Click(object sender, EventArgs e)
        {
            Frmexamresults f7 = new Frmexamresults();
            f7.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuserlogin f7 = new Frmuserlogin();
            f7.Show();
            this.Hide();
        }
    }
}
