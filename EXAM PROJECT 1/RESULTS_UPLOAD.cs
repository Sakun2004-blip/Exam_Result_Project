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
    public partial class Frmexamtypeofresultupload : Form
    {
        public Frmexamtypeofresultupload()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmadminselection f10= new Frmadminselection();
            f10.Show();
            this.Hide();
        }

        private void btnscholarship_Click(object sender, EventArgs e)
        {
            Frmgrade5scholarshipexamresultupload f10=new Frmgrade5scholarshipexamresultupload();
            f10.Show();
            this.Hide();
        }

        private void btnol_Click(object sender, EventArgs e)
        {
            frmolupload f10= new frmolupload();
            f10.Show();
            this.Hide();
        }

        private void btnal_Click(object sender, EventArgs e)
        {
            Frmalupload f10= new Frmalupload();
            f10.Show();
            this.Hide();
        }
    }
}
