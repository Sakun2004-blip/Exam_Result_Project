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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EXAM_PROJECT_1
{
    public partial class Frmrecorrectionregister : Form
    {
        public Frmrecorrectionregister()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            bool isvalid = true;
            if (txtindexno.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUE");
                isvalid = false;
            }
            else if (cbexaamtype.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUE");
                isvalid = false;

            }
            else if (cbyear.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUE");
                isvalid = false;
            }
            else if (cbsubject1.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUE");
                isvalid = false;
            }
            if (isvalid == true)
            {
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO dbo.RECORRECTION_RESULTS(INDEX_NO,EXAM_TYPE,EXAM_YEAR,SUBJECT_1,SUBJECT_2,SUBJECT_3)VALUES(@IN,@ET,@EY,@S1,@S2,@S3)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtindexno.Text);
                mycom.Parameters.AddWithValue("@ET", cbexaamtype.Text);
                mycom.Parameters.AddWithValue("@EY", cbyear.Text);
                mycom.Parameters.AddWithValue("@S1", cbsubject1.Text);
                mycom.Parameters.AddWithValue("@S2", cbsubject2.Text);
                mycom.Parameters.AddWithValue("@S3", cbsubject3.Text);
                mycom.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("REGISTRATION SUCCESSFULLY");

            }

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuserchoose f8 = new Frmuserchoose();
            f8.Show();
            this.Hide();
        }
    }
}
