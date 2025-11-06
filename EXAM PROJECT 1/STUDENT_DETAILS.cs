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
    public partial class Frmstudentdetails : Form
    {
        public Frmstudentdetails()
        {
            InitializeComponent();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            string Examtype = "";
            bool isvalid = true;
            if (cbscholarship.Checked)
            {
                Examtype = cbscholarship.Text;
            }
            else if (cbordinary.Checked)
            {
                Examtype = cbordinary.Text;
            }
            else if (cbadvanced.Checked)
            {
                Examtype = cbadvanced.Text;
            }
            else
            {
                MessageBox.Show("PLEASE ENTER THE EXAM TYPE");
                isvalid = false;
            }
            string Gender = "";
            if (rbmale.Checked)
            {
                Gender = rbmale.Text;
            }
            else if (rbfemale.Checked)
            {
                Gender = rbfemale.Text;
            }
            else
            {
                MessageBox.Show("PLEASE ENTER THE GENDER TYPE");
                isvalid = false;
            }
            if (txtindex.Text == "")
            {
                MessageBox.Show("PLESASE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtsurname.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtnextname.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtaddress.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (cbdistrict.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (dateTimePicker1.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtparent.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (txtschool.Text == "")
            {
                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }
            else if (cbyear.Text == "")
            {

                MessageBox.Show("PLESAE ENTER THE EMPTY VALUES");
                isvalid = false;
            }

                if (isvalid == true)
            { 
            
                string connstring = "Data Source=DESKTOP-7MLQDBG\\SQLEXPRESS;Initial Catalog=EXAMDB;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connstring);
                conn.Open();
                String myquery = "INSERT INTO dbo.STUDENT_DETAILS(INDEX_NO,SURNAME,NEXT_NAME,ADDRESS_S,DISTRICT,BIRTHDAY,GENDER,EXAM_TYPE,PARENT_NAME,SCHOOL,EXAM_YEAR) VALUES (@IN,@SN,@NN,@AD,@D,@BD,@G,@ET,@PN,@S,@EY)";
                SqlCommand mycom = new SqlCommand(myquery, conn);
                mycom.CommandType = CommandType.Text;
                mycom.Parameters.AddWithValue("@IN", txtindex.Text);
                mycom.Parameters.AddWithValue("@SN", txtsurname.Text);
                mycom.Parameters.AddWithValue("@NN", txtnextname.Text);
                mycom.Parameters.AddWithValue("@AD", txtaddress.Text);
                mycom.Parameters.AddWithValue("@D", cbdistrict.Text);
                mycom.Parameters.AddWithValue("@BD", dateTimePicker1.Text);
                mycom.Parameters.AddWithValue("@G", Gender);
                mycom.Parameters.AddWithValue("@ET", Examtype);
                mycom.Parameters.AddWithValue("@PN", txtparent.Text);
                mycom.Parameters.AddWithValue("@S", txtschool.Text);
                mycom.Parameters.AddWithValue("@EY", cbyear.Text);
                mycom.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("YOUR DETAILS REGISTERED SUCCESSFULLY");
                Frmpasswordorusername f4 = new Frmpasswordorusername();
                f4.Show();
                this.Hide();
            }
            
          
          



           

            

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ;
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            FrmUSER_LOGIN_BEGIN f2 = new FrmUSER_LOGIN_BEGIN();
            f2.Show();
            this.Hide();
        }
    }
}
