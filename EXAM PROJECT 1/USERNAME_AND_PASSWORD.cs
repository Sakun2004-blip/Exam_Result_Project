using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class Frmpasswordorusername : Form
    {
        public Frmpasswordorusername()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isvalid=true;

            if (txtindexno.Text== "")
            {
                MessageBox.Show("PLEASE ENTER YOUR INDEX NUMBER");
                isvalid = false;
            }
            else if (txtusername.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE USER_NAME");
                isvalid = false;
            }
            else if (txtpassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE PASSWORD");
                isvalid = false;
            }
            else if (txtCpassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE CONFIRM PASSWORD");
                isvalid = false;
            }
            if (isvalid == true)
            {
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO SECURITY_TABLE(PASSWORDS,USERS_NAME,INDEX_NO)VALUES(@P,@UN,@IN)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.Parameters.AddWithValue("@P", txtpassword.Text);
                mycom.Parameters.AddWithValue("@UN", txtusername.Text);
                mycom.Parameters.AddWithValue("@IN", txtindexno.Text);
                mycom.ExecuteNonQuery();
                if (txtpassword.Text != txtCpassword.Text)
                {
                    MessageBox.Show("PLEASE ENTER THE MATCHING PASSWORD");
                }
                else
                {
                    MessageBox.Show("YOUR USERNAME AND PASSWORD REGISTERED FOR THE SYSTEM");
                    Frmuserlogin f14 = new Frmuserlogin();
                    f14.Show();
                    this.Hide();
                }
            }
           


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
