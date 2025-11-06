using System.Windows.Forms;

namespace EXAM_PROJECT_1
{
    partial class FrmSHOW_AL_EXAM_RESULT_SHEET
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
            this.SUBJECT_1_NAME = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RESULT_1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBJECT_2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RESULT_2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SUBJECT_3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RESULT_3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Z_SCORE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DISTRICT_RANK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ISLAND_RANK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GENERAL_ENGLISH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.COMMON_GENERAL_TEST = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.SUBJECT_1_NAME,
            this.RESULT_1,
            this.SUBJECT_2,
            this.RESULT_2,
            this.SUBJECT_3,
            this.RESULT_3,
            this.Z_SCORE,
            this.DISTRICT_RANK,
            this.ISLAND_RANK,
            this.GENERAL_ENGLISH,
            this.COMMON_GENERAL_TEST});
            this.dataGridView1.Location = new System.Drawing.Point(38, 94);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1852, 150);
            this.dataGridView1.TabIndex = 0;
            // 
            // INDEX_NO
            // 
            this.INDEX_NO.FillWeight = 41.71123F;
            this.INDEX_NO.HeaderText = "INDEX_NO";
            this.INDEX_NO.MinimumWidth = 6;
            this.INDEX_NO.Name = "INDEX_NO";
            this.INDEX_NO.ReadOnly = true;
            // 
            // FULL_NAME
            // 
            this.FULL_NAME.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FULL_NAME.FillWeight = 200F;
            this.FULL_NAME.HeaderText = "FULL_NAME";
            this.FULL_NAME.MinimumWidth = 200;
            this.FULL_NAME.Name = "FULL_NAME";
            this.FULL_NAME.ReadOnly = true;
            // 
            // SUBJECT_1_NAME
            // 
            this.SUBJECT_1_NAME.FillWeight = 41.71123F;
            this.SUBJECT_1_NAME.HeaderText = "SUBJECT_1_NAME";
            this.SUBJECT_1_NAME.MinimumWidth = 6;
            this.SUBJECT_1_NAME.Name = "SUBJECT_1_NAME";
            this.SUBJECT_1_NAME.ReadOnly = true;
            // 
            // RESULT_1
            // 
            this.RESULT_1.FillWeight = 41.71123F;
            this.RESULT_1.HeaderText = "RESULT_1";
            this.RESULT_1.MinimumWidth = 6;
            this.RESULT_1.Name = "RESULT_1";
            this.RESULT_1.ReadOnly = true;
            // 
            // SUBJECT_2
            // 
            this.SUBJECT_2.FillWeight = 41.71123F;
            this.SUBJECT_2.HeaderText = "SUBJECT_2";
            this.SUBJECT_2.MinimumWidth = 6;
            this.SUBJECT_2.Name = "SUBJECT_2";
            this.SUBJECT_2.ReadOnly = true;
            // 
            // RESULT_2
            // 
            this.RESULT_2.FillWeight = 41.71123F;
            this.RESULT_2.HeaderText = "RESULT_2";
            this.RESULT_2.MinimumWidth = 6;
            this.RESULT_2.Name = "RESULT_2";
            this.RESULT_2.ReadOnly = true;
            // 
            // SUBJECT_3
            // 
            this.SUBJECT_3.FillWeight = 41.71123F;
            this.SUBJECT_3.HeaderText = "SUBJECT_3";
            this.SUBJECT_3.MinimumWidth = 6;
            this.SUBJECT_3.Name = "SUBJECT_3";
            this.SUBJECT_3.ReadOnly = true;
            // 
            // RESULT_3
            // 
            this.RESULT_3.FillWeight = 41.71123F;
            this.RESULT_3.HeaderText = "RESULT_3";
            this.RESULT_3.MinimumWidth = 6;
            this.RESULT_3.Name = "RESULT_3";
            this.RESULT_3.ReadOnly = true;
            // 
            // Z_SCORE
            // 
            this.Z_SCORE.FillWeight = 41.71123F;
            this.Z_SCORE.HeaderText = "Z_SCORE";
            this.Z_SCORE.MinimumWidth = 6;
            this.Z_SCORE.Name = "Z_SCORE";
            this.Z_SCORE.ReadOnly = true;
            // 
            // DISTRICT_RANK
            // 
            this.DISTRICT_RANK.FillWeight = 41.71123F;
            this.DISTRICT_RANK.HeaderText = "DISTRICT_RANK";
            this.DISTRICT_RANK.MinimumWidth = 6;
            this.DISTRICT_RANK.Name = "DISTRICT_RANK";
            this.DISTRICT_RANK.ReadOnly = true;
            // 
            // ISLAND_RANK
            // 
            this.ISLAND_RANK.FillWeight = 41.71123F;
            this.ISLAND_RANK.HeaderText = "ISLAND_RANK";
            this.ISLAND_RANK.MinimumWidth = 6;
            this.ISLAND_RANK.Name = "ISLAND_RANK";
            this.ISLAND_RANK.ReadOnly = true;
            // 
            // GENERAL_ENGLISH
            // 
            this.GENERAL_ENGLISH.FillWeight = 41.71123F;
            this.GENERAL_ENGLISH.HeaderText = "GENERAL_ENGLISH";
            this.GENERAL_ENGLISH.MinimumWidth = 6;
            this.GENERAL_ENGLISH.Name = "GENERAL_ENGLISH";
            this.GENERAL_ENGLISH.ReadOnly = true;
            // 
            // COMMON_GENERAL_TEST
            // 
            this.COMMON_GENERAL_TEST.FillWeight = 41.71123F;
            this.COMMON_GENERAL_TEST.HeaderText = "COMMON_GENERAL_TEST";
            this.COMMON_GENERAL_TEST.MinimumWidth = 6;
            this.COMMON_GENERAL_TEST.Name = "COMMON_GENERAL_TEST";
            this.COMMON_GENERAL_TEST.ReadOnly = true;
            // 
            // FrmSHOW_AL_EXAM_RESULT_SHEET
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.dataGridView1);
            this.Name = "FrmSHOW_AL_EXAM_RESULT_SHEET";
            this.Text = "SHOW_AL_EXAM_RESULT_SHEET";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DataGridViewTextBoxColumn INDEX_NO;
        private DataGridViewTextBoxColumn FULL_NAME;
        private DataGridViewTextBoxColumn SUBJECT_1_NAME;
        private DataGridViewTextBoxColumn RESULT_1;
        private DataGridViewTextBoxColumn SUBJECT_2;
        private DataGridViewTextBoxColumn RESULT_2;
        private DataGridViewTextBoxColumn SUBJECT_3;
        private DataGridViewTextBoxColumn RESULT_3;
        private DataGridViewTextBoxColumn Z_SCORE;
        private DataGridViewTextBoxColumn DISTRICT_RANK;
        private DataGridViewTextBoxColumn ISLAND_RANK;
        private DataGridViewTextBoxColumn GENERAL_ENGLISH;
        private DataGridViewTextBoxColumn COMMON_GENERAL_TEST;
    }
}