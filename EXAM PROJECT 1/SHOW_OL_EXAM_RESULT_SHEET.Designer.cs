using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    partial class FrmSHOW_OL_EXAM_RESULT_SHEET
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
            this.RELIGION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ENGLISH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MATHS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HISTORY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SCIENCE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SINHALA = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.FULL_NAME,
            this.RELIGION,
            this.ENGLISH,
            this.MATHS,
            this.HISTORY,
            this.SCIENCE,
            this.SINHALA,
            this.SUBJECT_1,
            this.SUBJECT_2,
            this.SUBJECT_3});
            this.dataGridView1.Location = new System.Drawing.Point(24, 72);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1832, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // INDEX_NO
            // 
            this.INDEX_NO.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.INDEX_NO.FillWeight = 50F;
            this.INDEX_NO.HeaderText = "INDEX_NO";
            this.INDEX_NO.MinimumWidth = 50;
            this.INDEX_NO.Name = "INDEX_NO";
            this.INDEX_NO.ReadOnly = true;
            // 
            // FULL_NAME
            // 
            this.FULL_NAME.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FULL_NAME.FillWeight = 150F;
            this.FULL_NAME.HeaderText = "FULL_NAME";
            this.FULL_NAME.MinimumWidth = 80;
            this.FULL_NAME.Name = "FULL_NAME";
            this.FULL_NAME.ReadOnly = true;
            // 
            // RELIGION
            // 
            this.RELIGION.FillWeight = 30.02925F;
            this.RELIGION.HeaderText = "RELIGION";
            this.RELIGION.MinimumWidth = 6;
            this.RELIGION.Name = "RELIGION";
            this.RELIGION.ReadOnly = true;
            // 
            // ENGLISH
            // 
            this.ENGLISH.FillWeight = 30.02925F;
            this.ENGLISH.HeaderText = "ENGLISH";
            this.ENGLISH.MinimumWidth = 6;
            this.ENGLISH.Name = "ENGLISH";
            this.ENGLISH.ReadOnly = true;
            // 
            // MATHS
            // 
            this.MATHS.FillWeight = 30.02925F;
            this.MATHS.HeaderText = "MATHS";
            this.MATHS.MinimumWidth = 6;
            this.MATHS.Name = "MATHS";
            this.MATHS.ReadOnly = true;
            // 
            // HISTORY
            // 
            this.HISTORY.FillWeight = 30.02925F;
            this.HISTORY.HeaderText = "HISTORY";
            this.HISTORY.MinimumWidth = 6;
            this.HISTORY.Name = "HISTORY";
            this.HISTORY.ReadOnly = true;
            // 
            // SCIENCE
            // 
            this.SCIENCE.FillWeight = 30.02925F;
            this.SCIENCE.HeaderText = "SCIENCE";
            this.SCIENCE.MinimumWidth = 6;
            this.SCIENCE.Name = "SCIENCE";
            this.SCIENCE.ReadOnly = true;
            // 
            // SINHALA
            // 
            this.SINHALA.FillWeight = 30.02925F;
            this.SINHALA.HeaderText = "SINHALA";
            this.SINHALA.MinimumWidth = 6;
            this.SINHALA.Name = "SINHALA";
            this.SINHALA.ReadOnly = true;
            // 
            // SUBJECT_1
            // 
            this.SUBJECT_1.FillWeight = 30.02925F;
            this.SUBJECT_1.HeaderText = "SUBJECT_1";
            this.SUBJECT_1.MinimumWidth = 6;
            this.SUBJECT_1.Name = "SUBJECT_1";
            this.SUBJECT_1.ReadOnly = true;
            // 
            // SUBJECT_2
            // 
            this.SUBJECT_2.FillWeight = 30.02925F;
            this.SUBJECT_2.HeaderText = "SUBJECT_2";
            this.SUBJECT_2.MinimumWidth = 6;
            this.SUBJECT_2.Name = "SUBJECT_2";
            this.SUBJECT_2.ReadOnly = true;
            // 
            // SUBJECT_3
            // 
            this.SUBJECT_3.FillWeight = 30.02925F;
            this.SUBJECT_3.HeaderText = "SUBJECT_3";
            this.SUBJECT_3.MinimumWidth = 6;
            this.SUBJECT_3.Name = "SUBJECT_3";
            this.SUBJECT_3.ReadOnly = true;
            // 
            // FrmSHOW_OL_EXAM_RESULT_SHEET
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmSHOW_OL_EXAM_RESULT_SHEET";
            this.Text = "SHOW_OL_EXAM_RESULT_SHEET";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DataGridViewTextBoxColumn INDEX_NO;
        private DataGridViewTextBoxColumn FULL_NAME;
        private DataGridViewTextBoxColumn RELIGION;
        private DataGridViewTextBoxColumn ENGLISH;
        private DataGridViewTextBoxColumn MATHS;
        private DataGridViewTextBoxColumn HISTORY;
        private DataGridViewTextBoxColumn SCIENCE;
        private DataGridViewTextBoxColumn SINHALA;
        private DataGridViewTextBoxColumn SUBJECT_1;
        private DataGridViewTextBoxColumn SUBJECT_2;
        private DataGridViewTextBoxColumn SUBJECT_3;
    }
}