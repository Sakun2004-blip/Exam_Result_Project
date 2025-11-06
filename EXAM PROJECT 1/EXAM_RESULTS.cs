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
    public partial class Frmexamresults : Form
    {
        public Frmexamresults()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
           
            string myquery = "";
            if (cbexam.Text == "GRADE 5 SCHOLARSHIP EXAMINATION") {
                myquery = "SELECT EXAM_YEAR,FULL_NAME,RESULTS FROM GRADE_5_SCHOLARSHIP_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";
            }
            else if (cbexam.Text == "G.C.E O/L EXAMINATION") {
                myquery = "SELECT EXAM_YEAR,FULL_NAME,NIC,RELIGION,ENGLISH,MATHS,HISTORY,SCIENCE,SINHALA,SUBJECT_1,SUBJECT_2,SUBJECT_3 FROM ORDINARY_LEVEL_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";
                }
            else if (cbexam.Text == "G.C.E A/L EXAMINATION") {
                myquery = "SELECT EXAM_YEAR,FULL_NAME,NIC,SUBJECT_STREAM,SUBJECT_1,RESULT_1,SUBJECT_2,RESULT_2,SUBJECT_3,RESULT_3,GENERAL_ENGLISH,COMMON_GENERAL_TEST,Z_SCORE,DISTRICT_RANK,ISLAND_RANK FROM ADVANCED_LEVEL_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";
                }
            string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            SqlCommand check = new SqlCommand(myquery, conn);
            check.Parameters.AddWithValue("@IN",txtindex.Text);
            check.Parameters.AddWithValue("@Y", cbyear.Text);
            SqlDataReader Reader = check.ExecuteReader();

            if (cbexam.Text == "GRADE 5 SCHOLARSHIP EXAMINATION")
            {
                while (Reader.Read())
                {
                    int year = Reader.GetInt32(0);
                    string name = Reader.GetString(1);
                    int Results = Reader.GetInt32(2);
                    FrmGRADE_5_SCHOLARSHIP_EXAM_RESULT_SHEET f11 = new FrmGRADE_5_SCHOLARSHIP_EXAM_RESULT_SHEET();
                    f11.setvalues(year, Results, name);
                    f11.Show();
                }
            }
            else if (cbexam.Text == "G.C.E O/L EXAMINATION")
            {
                while (Reader.Read())
                {
                    int year = Reader.GetInt32(0);
                    string name = Reader.GetString(1);
                    string NIC = Reader.GetString(2);
                    string Religion = Reader.GetString(3);
                    string English = Reader.GetString(4);
                    string Maths = Reader.GetString(5);
                    string History = Reader.GetString(6);
                    string Science = Reader.GetString(7);
                    string sinhala = Reader.GetString(8);
                    string Subject_1 = Reader.GetString(9);
                    string Subject_2 = Reader.GetString(10);
                    string Subject_3 = Reader.GetString(11);
                    FrmORDINARY_LEVEL_RESULT_SHEET f12 = new FrmORDINARY_LEVEL_RESULT_SHEET();
                    f12.setvalues(year, name, NIC, Religion, English, Maths, History, Science, sinhala, Subject_1, Subject_2, Subject_3);
                    f12.Show();
                }
            }
            else if (cbexam.Text == "G.C.E A/L EXAMINATION")
            {
                while (Reader.Read())
                {
                    int year = Reader.GetInt32(0);
                    string name = Reader.GetString(1);
                    string NIC = Reader.GetString(2);
                    string subject_stream = Reader.GetString(3);
                    string subject_1 = Reader.GetString(4);
                    string result_1 = Reader.GetString(5);
                    string subject_2 = Reader.GetString(6);
                    string result_2 = Reader.GetString(7);
                    string subject_3 = Reader.GetString(8);
                    string result_3 = Reader.GetString(9);
                    string general_english = Reader.GetString(10);
                    int common_general_test = Reader.GetInt32(11);
                    Double z_score = Reader.GetDouble(12);
                    int district_rank = Reader.GetInt32(13);
                    int island_rank = Reader.GetInt32(14);
                    FrmADVANCED_LEVEL_EXAM_RESULT_SHEET f13=new FrmADVANCED_LEVEL_EXAM_RESULT_SHEET();
                    f13.setvalues(year,name, NIC, subject_stream, subject_1,result_1, subject_2,result_2,subject_3,result_3,general_english, common_general_test,z_score, district_rank, island_rank);
                    f13.Show();
                }
            }


                conn.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuserchoose f9= new Frmuserchoose();
            f9.Show();
            this.Hide();
        }
    }
}
