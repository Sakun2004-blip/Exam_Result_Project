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
    public partial class Frmadminselection : Form
    {
        public Frmadminselection()
        {
            InitializeComponent();
        }

        private void btnshowresultexaminations_Click(object sender, EventArgs e)
        {
            FrmSHOW_RESULTS f16 = new FrmSHOW_RESULTS();
            f16.Show();
            this.Hide();
        }

        private void btnincluderesult_Click(object sender, EventArgs e)
        {
            Frmexamtypeofresultupload f17 = new Frmexamtypeofresultupload();
            f17.Show();
            this.Hide();
        }

        private void btnupdateresult_Click(object sender, EventArgs e)
        {
            FrmUPDATE_SELECTION f18= new FrmUPDATE_SELECTION();
            f18.Show();
            this.Hide();
        }

        private void btncancellationresult_Click(object sender, EventArgs e)
        {
            FrmCANCELL_RESULT f19 = new FrmCANCELL_RESULT();
            f19.Show();
            this.Hide();
        }

        private void btnrecorrectionresult_Click(object sender, EventArgs e)
        {

            FrmRECORRECTION_LIST_SHOW f20=new FrmRECORRECTION_LIST_SHOW();
            f20.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Frmuseroradmin f21 = new Frmuseroradmin();
            f21.Show();
            this.Hide();
        }
    }
}
