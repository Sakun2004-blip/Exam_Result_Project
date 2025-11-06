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
    public partial class Frmadminlogin : Form
    {
        public Frmadminlogin()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            if (txtusername.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (mtpassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            
                string t_Username = "Admin@2024";
                string t_password = "Admin123";
                if (txtusername.Text == t_Username && mtpassword.Text == t_password)
                {

                    MessageBox.Show("LOGIN SUCESSFULLY");
                    Frmadminselection f15 = new Frmadminselection();
                    f15.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("LOGIN FAILED ! TRY AGAIN");
                }
            



          
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuseroradmin f16= new Frmuseroradmin();
            f16.Show();
            this.Hide();
        }
    }
}
