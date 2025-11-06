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
    public partial class Frmuserlogin : Form
    {
        public Frmuserlogin()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
          
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String mycom = "SELECT PASSWORDS,USERS_NAME FROM dbo.SECURITY_TABLE WHERE INDEX_NO=@IN AND USERS_NAME=@UN AND PASSWORDS=@P";
                SqlCommand check = new SqlCommand(mycom, conn);
                check.Parameters.AddWithValue("@P", mtbpassword.Text);
                check.Parameters.AddWithValue("@UN", txtusername.Text);
                check.Parameters.AddWithValue("@IN", txtindexno.Text);
                SqlDataReader Reader = check.ExecuteReader();
                string user_name = "";
                while (Reader.Read())
                {
                    user_name = Reader.GetString(1);
                }
                if (user_name == "")
                {
                    MessageBox.Show("INVALID USER");
                }
                else
                {
                    MessageBox.Show("LOGIN SUCCESSFULL");
                    Frmuserchoose f5 = new Frmuserchoose();
                    f5.Show();
                    this.Hide();
                }
            
           



        }

        private void btnforgotpassword_Click(object sender, EventArgs e)
        {
            Frmreset f5 = new Frmreset();
            f5.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmUSER_LOGIN_BEGIN f6 = new FrmUSER_LOGIN_BEGIN();
            f6.Show();
            this.Hide();
        }
    }
}
