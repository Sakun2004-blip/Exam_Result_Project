using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    public partial class FrmORDINARY_LEVEL_RESULT_SHEET : Form
    {
        public FrmORDINARY_LEVEL_RESULT_SHEET()
        {
            InitializeComponent();
        }
        public void setvalues(int Year, string name, string NIC, string Religion,string English, string Maths, string History, string Science, string sinhala, string Subject_1, string Subject_2, string Subject_3)
        {
            txtyear.Text = Year.ToString();
            txtfullname.Text = name;
            txtnic.Text = NIC;
            txtreligion.Text = Religion;
            txtenglish.Text = English;
            txtmaths.Text = Maths;
            txthistory.Text = History;
            txtscience.Text = Science;
            txtsinhala.Text = sinhala;
            txtsubject_1.Text = Subject_1;
            txtsubject_2.Text = Subject_2;
            txtsubject_3.Text = Subject_3;

        }

        private void ORDINARY_LEVEL_RESULT_SHEET_Load(object sender, EventArgs e)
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
