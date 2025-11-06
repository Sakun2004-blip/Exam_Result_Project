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
    public partial class FrmRECORRECTION_LIST_SHOW : Form
    {
        public FrmRECORRECTION_LIST_SHOW()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmadminselection f21 = new Frmadminselection();
            f21.Show();
            this.Hide();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string mysql = "";
            if (cbexamtype.Text == "G.C.E O/L EXAMINATION")
            {
                mysql = "SELECT INDEX_NO,EXAM_TYPE,SUBJECT_1,SUBJECT_2,SUBJECT_3 FROM RECORRECTION_RESULTS WHERE EXAM_YEAR=@Y";
            }
            else if (cbexamtype.Text == "G.C.E A/L EXAMINATION")
            {
                mysql = "SELECT INDEX_NO,EXAM_TYPE,SUBJECT_1,SUBJECT_2,SUBJECT_3 FROM RECORRECTION_RESULTS WHERE EXAM_YEAR=@Y";
            }

            string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            SqlCommand check = new SqlCommand(mysql, conn);
            check.Parameters.AddWithValue("@Y", cbyear.Text);
            check.Parameters.AddWithValue("@ET", cbexamtype.Text);
            SqlDataReader Reader = check.ExecuteReader();
            if (cbexamtype.Text == "G.C.E O/L EXAMINATION") {
                FrmLIST_OF_RECORRECTION_STUDENTS f16 = new FrmLIST_OF_RECORRECTION_STUDENTS();
                while (Reader.Read())
                {
                    string[] row = { Reader.GetInt32(0).ToString(), Reader.GetString(1), Reader.GetString(2), Reader.GetString(3), Reader.GetString(4) };
                    f16.GetDataGrid().Rows.Add(row);
                    f16.Show();
                }
            }
            else if(cbexamtype.Text =="G.C.E A/L EXAMINATION") {
                FrmLIST_OF_RECORRECTION_STUDENTS f16 = new FrmLIST_OF_RECORRECTION_STUDENTS();
                while (Reader.Read())
                {
                    string[] row = { Reader.GetInt32(0).ToString(), Reader.GetString(1), Reader.GetString(2), Reader.GetString(3),Reader.GetString(4) };
                    f16.GetDataGrid().Rows.Add(row);
                    f16.Show();
                }
            }
            conn.Close();






        }
    }
}
