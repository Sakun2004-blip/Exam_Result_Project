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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace EXAM_PROJECT_1
{
    public partial class FrmCANCELL_RESULT : Form
    {
        public FrmCANCELL_RESULT()
        {
            InitializeComponent();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmadminselection f13 = new Frmadminselection();
            f13.Show();
            this.Hide();

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            string myquery = "";
            if (cbexamtype.Text == "GRADE 5 SCHOLARSHIP EXAMINATION")
            {
                myquery = "DELETE FROM dbo.GRADE_5_SCHOLARSHIP_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";
            }
            else if (cbexamtype.Text == "G.C.E ORDINARY LEVEL EXAMINATION")
            {
                myquery = "DELETE FROM dbo.ORDINARY_LEVEL_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";          
            }
            else if (cbexamtype.Text == "G.C.E ADVANCED LEVEL EXAMINATION")
            {
                myquery = "DELETE FROM dbo.ADVANCED_LEVEL_EXAM_RESULTS_TABLE WHERE INDEX_NO=@IN AND EXAM_YEAR=@Y";
            }


            string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connstring);
            conn.Open();
            SqlCommand mycom = new SqlCommand(myquery, conn);
            //mycom.CommandType = CommandType.Text;
            mycom.Parameters.AddWithValue("@IN",txtindexno.Text);
            mycom.Parameters.AddWithValue("@Y", cbyear.Text);
           // mycom.Parameters.AddWithValue("@CB",cbexamtype.Text);
            SqlDataReader reader= mycom.ExecuteReader();
            MessageBox.Show("Result Cancelation Success");
        }
    }
}
