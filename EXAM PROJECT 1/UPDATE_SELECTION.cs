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
    public partial class FrmUPDATE_SELECTION : Form
    {
        public FrmUPDATE_SELECTION()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmadminselection f11= new Frmadminselection();
            f11.Show();
            this.Hide();
        }

        private void btnSE_Update_Click(object sender, EventArgs e)
        {
            bool isvalid=true;
            if (txtse_indexno.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtse_newresult.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (cbse_year.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (isvalid == true)
            {
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "UPDATE GRADE_5_SCHOLARSHIP_EXAM_RESULTS_TABLE SET RESULTS = @R WHERE EXAM_YEAR = @EY AND INDEX_NO = @IN";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtse_indexno.Text);
                mycom.Parameters.AddWithValue("@EY", cbse_year.Text);
                mycom.Parameters.AddWithValue("@R", txtse_newresult.Text);
                mycom.ExecuteNonQuery();
                MessageBox.Show("RESULT UPDATE SUCESSFULLY");
                conn.Close();
            }
        }

        private void btnol_update_Click(object sender, EventArgs e)
        {
            string myquery = "";
            bool isvalid = true;
            if (cbol_year.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (cbol_subject.Text== "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (cbol_newresult.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (txtol_indexno.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (isvalid == true)
            {
                if (cbol_subject.Text == "RELIGION")
                {

                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET RELIGION=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "SINHALA")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET SINHALA=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "ENGLISH")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET ENGLISH=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "HISTORY")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET HISTORY=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "SCIENCE")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET SCIENCE=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "MATHS")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET MATHS=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "SUBJECT_1")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET SUBJECT_1=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "SUBJECT_2")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET SUBJECT_2=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }
                else if (cbol_subject.Text == "SUBJECT_3")
                {
                    myquery = "UPDATE dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE SET SUBJECT_3=@NR WHERE EXAM_YEAR=@EY AND INDEX_NO=@IN";
                }

                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                SqlCommand mycom = new SqlCommand(myquery, conn);
                //mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtol_indexno.Text);
                mycom.Parameters.AddWithValue("@EY", cbol_year.Text);
                mycom.Parameters.AddWithValue("@NR", cbol_newresult.Text);
                SqlDataReader reader = mycom.ExecuteReader();
                MessageBox.Show("RESULT UPDATE SUCESSFULLY");
                conn.Close();
            }
        }

        private void btnal_update_Click(object sender, EventArgs e)
        {
            string myquery = "";
            bool isvalid=true;
            if (cbal_year.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtal_indexno.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtdistrictrank.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtislandrank.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtal_zscore.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (cbal_newresult.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (cbal_subject.Text == "")
            {
                MessageBox.Show("PLEASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            if (isvalid == true)
            {

                if (cbal_subject.Text == "SUBJECT_1_RESULT")
                {
                    myquery = "UPDATE ADVANCED_LEVEL_EXAM_RESULTS_TABLE SET RESULT_1=@NR,DISTRICT_RANK=@DR,ISLAND_RANK=@IR,Z_SCORE=@ZS WHERE INDEX_NO=@IN AND EXAM_YEAR=@EY";

                }
                else if (cbal_subject.Text == "SUBJECT_2_RESULT")
                {
                    myquery = "UPDATE ADVANCED_LEVEL_EXAM_RESULTS_TABLE SET RESULT_2=@NR,DISTRICT_RANK=@DR,ISLAND_RANK=@IR,Z_SCORE=@ZS WHERE INDEX_NO=@IN AND EXAM_YEAR=@EY";
                }
                else if (cbal_subject.Text == "SUBJECT_3_RESULT")
                {
                    myquery = "UPDATE ADVANCED_LEVEL_EXAM_RESULTS_TABLE SET RESULT_3=@NR,DISTRICT_RANK=@DR,ISLAND_RANK=@IR,Z_SCORE=@ZS WHERE INDEX_NO=@IN AND EXAM_YEAR=@EY";
                }
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtal_indexno.Text);
                mycom.Parameters.AddWithValue("@ZS", txtal_zscore.Text);
                mycom.Parameters.AddWithValue("@EY", cbal_year.Text);
                mycom.Parameters.AddWithValue("@NR", cbal_newresult.Text);
                mycom.Parameters.AddWithValue("@IR", txtislandrank.Text);
                mycom.Parameters.AddWithValue("@DR", txtdistrictrank.Text);
                SqlDataReader reader = mycom.ExecuteReader();
                // mycom.ExecuteNonQuery();
                MessageBox.Show("RESULT UPDATE SUCESSFULLY");
                conn.Close();
            }
        }

        
    }
}
