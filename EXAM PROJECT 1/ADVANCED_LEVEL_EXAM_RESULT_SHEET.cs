using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class FrmADVANCED_LEVEL_EXAM_RESULT_SHEET : Form
    {
        public FrmADVANCED_LEVEL_EXAM_RESULT_SHEET()
        {
            InitializeComponent();
        }
        public void setvalues(int year,string name,string NIC,string subject_stream,string subject_1,string result_1,string subject_2,string result_2,string subject_3,string result_3,string general_english,int common_general_test,Double z_score,int district_rank,int island_rank)
        {
            txtyear.Text = year.ToString();
            txtfullname.Text = name;
            txtnic.Text = NIC;
            txtstream.Text = subject_stream;
            txtsubject_1name.Text = subject_1;
            txtsubject_1result.Text = result_1;
            txtsubject_2name.Text = subject_2;
            txtsubject_2result.Text = result_2;
            txtsubject_3name.Text = subject_3;
            txtsubject_3result.Text = result_3;
            txtgenglish.Text = general_english;
            txtcgt.Text = common_general_test.ToString();
            txtzscore.Text = z_score.ToString();
            txtdrank.Text = district_rank.ToString();
            txtirank.Text = island_rank.ToString();

        }

        private void ADVANCED_LEVEL_EXAM_RESULT_SHEET_Load(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmexamresults f12= new Frmexamresults();
            f12.Show();
            this.Hide();
        }
    }
}
