using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class Frmreset : Form
    {
        public Frmreset()
        {
            InitializeComponent();
        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            if (txtindex.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE INDEX NUMBER");
            }
            else if (txtnewpassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE NEW PASSWORD");
            }
            else if (txtconfirmpassword.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE  CONFIRM PASSWORD");
            }
            else if (txtnewpassword.Text != txtconfirmpassword.Text)
            {
                MessageBox.Show("DO NOT MATCHING NEW PASSWORD AND CONFIRM PASSWORD");
            }
            string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            String myquery = "UPDATE SECURITY_TABLE SET Passwords=@NP WHERE INDEX_NO=@IN";
            SqlCommand mycom = new SqlCommand(myquery, conn);
            mycom.Parameters.AddWithValue("@NP", txtnewpassword.Text);
            mycom.Parameters.AddWithValue("@IN", txtindex.Text);
            mycom.ExecuteNonQuery();
            MessageBox.Show("PASSWORD RESET SUCCESSFULL");
            Frmuserlogin f5 = new Frmuserlogin();
            f5.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuserlogin f5= new Frmuserlogin();
            f5.Show();
            this.Hide();
        }
    }
}
