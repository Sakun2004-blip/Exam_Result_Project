using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    partial class FrmLIST_OF_RECORRECTION_STUDENTS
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
            this.EXAM_TYPE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBJECT_1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBJECT_2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBJECT_3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.INDEX_NO,
            this.EXAM_TYPE,
            this.SUBJECT_1,
            this.SUBJECT_2,
            this.SUBJECT_3});
            this.dataGridView1.Location = new System.Drawing.Point(219, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1178, 150);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // INDEX_NO
            // 
            this.INDEX_NO.FillWeight = 58.15508F;
            this.INDEX_NO.HeaderText = "INDEX_NO";
            this.INDEX_NO.MinimumWidth = 6;
            this.INDEX_NO.Name = "INDEX_NO";
            this.INDEX_NO.ReadOnly = true;
            // 
            // EXAM_TYPE
            // 
            this.EXAM_TYPE.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.EXAM_TYPE.FillWeight = 267.3797F;
            this.EXAM_TYPE.HeaderText = "EXAM_TYPE";
            this.EXAM_TYPE.MinimumWidth = 100;
            this.EXAM_TYPE.Name = "EXAM_TYPE";
            this.EXAM_TYPE.ReadOnly = true;
            // 
            // SUBJECT_1
            // 
            this.SUBJECT_1.FillWeight = 58.15508F;
            this.SUBJECT_1.HeaderText = "SUBJECT_1";
            this.SUBJECT_1.MinimumWidth = 6;
            this.SUBJECT_1.Name = "SUBJECT_1";
            this.SUBJECT_1.ReadOnly = true;
            // 
            // SUBJECT_2
            // 
            this.SUBJECT_2.FillWeight = 58.15508F;
            this.SUBJECT_2.HeaderText = "SUBJECT_2";
            this.SUBJECT_2.MinimumWidth = 6;
            this.SUBJECT_2.Name = "SUBJECT_2";
            this.SUBJECT_2.ReadOnly = true;
            // 
            // SUBJECT_3
            // 
            this.SUBJECT_3.FillWeight = 58.15508F;
            this.SUBJECT_3.HeaderText = "SUBJECT_3";
            this.SUBJECT_3.MinimumWidth = 6;
            this.SUBJECT_3.Name = "SUBJECT_3";
            this.SUBJECT_3.ReadOnly = true;
            // 
            // FrmLIST_OF_RECORRECTION_STUDENTS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmLIST_OF_RECORRECTION_STUDENTS";
            this.Text = "LIST_OF_RECORRECTION_STUDENTS";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DataGridViewTextBoxColumn INDEX_NO;
        private DataGridViewTextBoxColumn EXAM_TYPE;
        private DataGridViewTextBoxColumn SUBJECT_1;
        private DataGridViewTextBoxColumn SUBJECT_2;
        private DataGridViewTextBoxColumn SUBJECT_3;
    }
}