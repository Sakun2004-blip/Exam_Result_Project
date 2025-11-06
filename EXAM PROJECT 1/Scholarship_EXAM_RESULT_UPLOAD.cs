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
    public partial class Frmgrade5scholarshipexamresultupload : Form
    {
        public Frmgrade5scholarshipexamresultupload()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmexamtypeofresultupload f20= new Frmexamtypeofresultupload();
            f20.Show();
            this.Hide();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            bool isvalid = true;
            if (txtfullname.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtindex.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtresults.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            if (isvalid == true)
            {
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO dbo.GRADE_5_SCHOLARSHIP_EXAM_RESULTS_TABLE VALUES(@IN,@FN,@EY,@R)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtindex.Text);
                mycom.Parameters.AddWithValue("@EY", cbyear.Text);
                mycom.Parameters.AddWithValue("@FN", txtfullname.Text);
                mycom.Parameters.AddWithValue("@R", txtresults.Text);
                mycom.ExecuteNonQuery();
                MessageBox.Show("DEATILS REGISTRATION SUCCESSFULLY");
                Frmexamtypeofresultupload f12 = new Frmexamtypeofresultupload();
                f12.Show();
                this.Hide();
            }

        }
    }
}
