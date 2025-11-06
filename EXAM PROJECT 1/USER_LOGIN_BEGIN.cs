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
    public partial class FrmUSER_LOGIN_BEGIN : Form
    {
        public FrmUSER_LOGIN_BEGIN()
        {
            InitializeComponent();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            Frmstudentdetails f6 = new Frmstudentdetails();
            f6.Show();
            this.Hide();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            Frmuserlogin f6 = new Frmuserlogin();
            f6.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuseroradmin f6 = new Frmuseroradmin();
            f6.Show();
            this.Hide();
        }
    }
}
