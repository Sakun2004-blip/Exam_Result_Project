using System.Data;
using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    partial class FrmSHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

      
        public DataGridView GetDataGrid()
        {
            return dataGridView1;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.INDEX_NO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FULL_NAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RESULT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.INDEX_NO,
            this.FULL_NAME,
            this.RESULT});
            this.dataGridView1.Location = new System.Drawing.Point(478, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(925, 207);
            this.dataGridView1.TabIndex = 0;
            // 
            // INDEX_NO
            // 
            this.INDEX_NO.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.INDEX_NO.FillWeight = 10F;
            this.INDEX_NO.HeaderText = "INDEX_NO";
            this.INDEX_NO.MinimumWidth = 10;
            this.INDEX_NO.Name = "INDEX_NO";
            this.INDEX_NO.ReadOnly = true;
            // 
            // FULL_NAME
            // 
            this.FULL_NAME.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FULL_NAME.FillWeight = 40F;
            this.FULL_NAME.HeaderText = "FULL_NAME";
            this.FULL_NAME.MinimumWidth = 40;
            this.FULL_NAME.Name = "FULL_NAME";
            this.FULL_NAME.ReadOnly = true;
            // 
            // RESULT
            // 
            this.RESULT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.RESULT.FillWeight = 8F;
            this.RESULT.HeaderText = "RESULT";
            this.RESULT.MinimumWidth = 8;
            this.RESULT.Name = "RESULT";
            this.RESULT.ReadOnly = true;
            // 
            // FrmSHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmSHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST";
            this.Text = "SHOW_GRADE_5_SCHOLARSHIP_EXAM_STUDENT_LIST";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DataGridViewTextBoxColumn INDEX_NO;
        private DataGridViewTextBoxColumn FULL_NAME;
        private DataGridViewTextBoxColumn RESULT;
    }
}