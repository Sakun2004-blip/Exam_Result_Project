using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class FrmSHOW_RESULTS : Form
    {
        public FrmSHOW_RESULTS()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            String mysql = "";
            if (cbexamtype.Text == "GRADE 5 SCHOLAR SHIP EXAMINATION")
            {
                mysql = "SELECT INDEX_NO,FULL_NAME,RESULTS FROM GRADE_5_SCHOlARSHIP_EXAM_RESULTS_TABLE WHERE EXAM_YEAR=@Y";
            }
            else if (cbexamtype.Text == "G.C.E O/L EXAMINATION")
            {
                mysql = "SELECT INDEX_NO,FULL_NAME,RELIGION,ENGLISH,MATHS,HISTORY,SCIENCE,SINHALA,SUBJECT_1,SUBJECT_2,SUBJECT_3 FROM ORDINARY_LEVEL_EXAM_RESULTS_TABLE WHERE EXAM_YEAR=@Y";
            }
            else if (cbexamtype.Text == "G.C.E A/L EXAMINATION")
            {
                mysql = "SELECT INDEX_NO,FULL_NAME,SUBJECT_1,RESULT_1,SUBJECT_2,RESULT_2,SUBJECT_3,RESULT_3,Z_SCORE,DISTRICT_RANK,ISLAND_RANK,GENERAL_ENGLISH,COMMON_GENERAL_TEST FROM ADVANCED_LEVEL_EXAM_RESULTS_TABLE WHERE EXAM_YEAR=@Y";
            }

            string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            SqlCommand check = new SqlCommand(mysql, conn);
            check.Parameters.AddWithValue("@Y", cbyear.Text);
            SqlDataReader Reader = check.ExecuteReader();
            if (cbexamtype.Text == "GRADE 5 SCHOLAR SHIP EXAMINATION")
            {

                FrmSHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST f13 = new FrmSHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST();
                while (Reader.Read())
                {
                    string[] row = { Reader.GetInt32(0).ToString(), Reader.GetString(1), Reader.GetInt32(2).ToString() };
                    f13.GetDataGrid().Rows.Add(row);


                }
                f13.Show();
            }
            else if (cbexamtype.Text == "G.C.E O/L EXAMINATION")
            {
                FrmSHOW_OL_EXAM_RESULT_SHEET F14 = new FrmSHOW_OL_EXAM_RESULT_SHEET();
                while (Reader.Read())
                {
                    string[] row = { Reader.GetInt32(0).ToString(), Reader.GetString(1), Reader.GetString(2), Reader.GetString(3), Reader.GetString(4), Reader.GetString(5), Reader.GetString(6), Reader.GetString(7), Reader.GetString(8), Reader.GetString(9), Reader.GetString(10) };
                    F14.GetDataGrid().Rows.Add(row);
                }
                F14.Show();

            }
            else if (cbexamtype.Text == "G.C.E A/L EXAMINATION")
            {
                FrmSHOW_AL_EXAM_RESULT_SHEET f15 = new FrmSHOW_AL_EXAM_RESULT_SHEET();
                while (Reader.Read())
                {
                    string[] row = { Reader.GetInt32(0).ToString(), Reader.GetString(1), Reader.GetString(2), Reader.GetString(3), Reader.GetString(4), Reader.GetString(5), Reader.GetString(6), Reader.GetString(7), Reader.GetDouble(8).ToString(), Reader.GetInt32(9).ToString(), Reader.GetInt32(10).ToString(), Reader.GetString(11).ToString(), Reader.GetInt32(12).ToString() };
                    f15.GetDataGrid().Rows.Add(row);
                }
                f15.Show();
            }
            





                    conn.Close();

        }

        private void btnok_Click(object sender, EventArgs e)
        {
            Frmadminselection f20= new Frmadminselection();
            f20.Show();
            this.Hide();
        }
    }
}
