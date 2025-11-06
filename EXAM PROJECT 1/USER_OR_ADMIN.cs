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
    public partial class Frmuseroradmin : Form
    {
        public Frmuseroradmin()
        {
            InitializeComponent();
        }

        private void btnuser_Click(object sender, EventArgs e)
        {
            FrmUSER_LOGIN_BEGIN F1= new FrmUSER_LOGIN_BEGIN();
            F1.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnadmin_Click(object sender, EventArgs e)
        {
            Frmadminlogin f2= new Frmadminlogin();
            f2.Show();
            this.Hide();
        }
    }
}
