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
    public partial class frmolupload : Form
    {
        public frmolupload()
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
            bool isvalid=true;
            if (txtindex.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtfullname.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtnic.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (cbreligion.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbenglish.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbhistory.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbmaths.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbscience.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbsinhala.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbsubject1.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbsubject2.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbsubject3.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY SUBJECT RESULT");
            }
            else if (cbyear.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            if (isvalid == true)
            {

                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE(INDEX_NO,FULL_NAME,NIC,RELIGION,ENGLISH,MATHS,HISTORY,SCIENCE,SINHALA,SUBJECT_1,SUBJECT_2,SUBJECT_3,EXAM_YEAR) VALUES (@IN,@FN,@NIC,@RE,@EN,@MA,@HI,@SC,@SI,@S1,@S2,@S3,@EY)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtindex.Text);
                mycom.Parameters.AddWithValue("@EY", cbyear.Text);
                mycom.Parameters.AddWithValue("@FN", txtfullname.Text);
                mycom.Parameters.AddWithValue("@NIC", txtnic.Text);
                mycom.Parameters.AddWithValue("@RE", cbreligion.Text);
                mycom.Parameters.AddWithValue("@EN", cbenglish.Text);
                mycom.Parameters.AddWithValue("@MA", cbmaths.Text);
                mycom.Parameters.AddWithValue("@HI", cbhistory.Text);
                mycom.Parameters.AddWithValue("@SC", cbscience.Text);
                mycom.Parameters.AddWithValue("@SI", cbsinhala.Text);
                mycom.Parameters.AddWithValue("@S1", cbsubject1.Text);
                mycom.Parameters.AddWithValue("@S2", cbsubject2.Text);
                mycom.Parameters.AddWithValue("@S3", cbsubject3.Text);
                mycom.ExecuteNonQuery();
                MessageBox.Show("DEATILS REGISTRATION SUCCESSFULLY");
                Frmexamtypeofresultupload f12 = new Frmexamtypeofresultupload();
                f12.Show();
                this.Hide();
            }
        }
    }
}
