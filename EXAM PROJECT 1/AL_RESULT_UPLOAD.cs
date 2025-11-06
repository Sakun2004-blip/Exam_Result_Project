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
    public partial class Frmalupload : Form
    {
        public Frmalupload()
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
            else if (txtdistrictrank.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtislandrank.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
            }
            else if (txtcgt.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE COMMON GENERAL TEST MARKS");
            }
            else if (txtzscore.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE Z SCORE");
            }
            else if (cbsubject1.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_1 NAME");
            }
            else if (cbsubject2.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_2 NAME");
            }
            else if (cbsubject3.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_3 NAME");
            }
            else if (cb1result.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_1 RESULT");
            }
            else if (cbresult2.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_2 RESULT");
            }
            else if (cbresult3.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_3 RESULT");
            }
            else if (cbstram.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE SUBJECT_STREAM");
            }
            else if (txtnic.Text == "")
            {
                isvalid = false;
                MessageBox.Show("PLEASE ENTER THE NIC NUMBER");
            }
                
                if (isvalid == true)
            {
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO dbo.ADVANCED_LEVEL_EXAM_RESULTS_TABLE(INDEX_NO,FULL_NAME,NIC,SUBJECT_STREAM,SUBJECT_1,RESULT_1,SUBJECT_2,RESULT_2,SUBJECT_3,RESULT_3,GENERAL_ENGLISH,COMMON_GENERAL_TEST,Z_SCORE,DISTRICT_RANK,ISLAND_RANK,EXAM_YEAR) VALUES (@IN,@FN,@NIC,@SS,@S1,@R1,@S2,@R2,@S3,@R3,@GE,@CGT,@ZS,@DR,@IR,@EY)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtindex.Text);
                mycom.Parameters.AddWithValue("@EY", cbyear.Text);
                mycom.Parameters.AddWithValue("@FN", txtfullname.Text);
                mycom.Parameters.AddWithValue("@NIC", txtnic.Text);
                mycom.Parameters.AddWithValue("@SS",cbstram.Text);
                mycom.Parameters.AddWithValue("@S1", cbsubject1.Text);
                mycom.Parameters.AddWithValue("@R1", cb1result.Text);
                mycom.Parameters.AddWithValue("@S2", cbsubject2.Text);
                mycom.Parameters.AddWithValue("@R2", cbresult2.Text);
                mycom.Parameters.AddWithValue("@S3", cbsubject3.Text);
                mycom.Parameters.AddWithValue("@R3",cbresult3.Text);
                mycom.Parameters.AddWithValue("@GE", cbenglish.Text);
                mycom.Parameters.AddWithValue("@ZS", txtzscore.Text);
                mycom.Parameters.AddWithValue("@DR", txtdistrictrank.Text);
                mycom.Parameters.AddWithValue("@IR", txtislandrank.Text);
                mycom.Parameters.AddWithValue("@CGT",txtcgt.Text);
                mycom.ExecuteNonQuery();
                MessageBox.Show("DEATILS REGISTRATION SUCCESSFULLY");
                Frmexamtypeofresultupload f12 = new Frmexamtypeofresultupload();
                f12.Show();
                this.Hide();
            }
        }
    }
}
