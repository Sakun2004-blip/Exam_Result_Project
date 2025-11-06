namespace EXAM_PROJECT_1
{
    partial class Frmexamresults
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtindex = new System.Windows.Forms.TextBox();
            this.cbyear = new System.Windows.Forms.ComboBox();
            this.cbexam = new System.Windows.Forms.ComboBox();
            this.btnback = new System.Windows.Forms.Button();
            this.btnsubmit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(584, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(501, 80);
            this.label1.TabIndex = 0;
            this.label1.Text = "EXAM RESULTS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Highlight;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(368, 386);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 36);
            this.label2.TabIndex = 2;
            this.label2.Text = "YEAR";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Highlight;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(881, 386);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 36);
            this.label3.TabIndex = 3;
            this.label3.Text = "EXAM";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Highlight;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(503, 519);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 36);
            this.label4.TabIndex = 4;
            this.label4.Text = "INDEX NO";
            // 
            // txtindex
            // 
            this.txtindex.Location = new System.Drawing.Point(676, 519);
            this.txtindex.Name = "txtindex";
            this.txtindex.Size = new System.Drawing.Size(467, 22);
            this.txtindex.TabIndex = 5;
            // 
            // cbyear
            // 
            this.cbyear.FormattingEnabled = true;
            this.cbyear.Items.AddRange(new object[] {
            "2022",
            "2023",
            "2024"});
            this.cbyear.Location = new System.Drawing.Point(493, 386);
            this.cbyear.Name = "cbyear";
            this.cbyear.Size = new System.Drawing.Size(177, 24);
            this.cbyear.TabIndex = 6;
            // 
            // cbexam
            // 
            this.cbexam.FormattingEnabled = true;
            this.cbexam.Items.AddRange(new object[] {
            "GRADE 5 SCHOLARSHIP EXAMINATION",
            "G.C.E O/L EXAMINATION",
            "G.C.E A/L EXAMINATION"});
            this.cbexam.Location = new System.Drawing.Point(1007, 386);
            this.cbexam.Name = "cbexam";
            this.cbexam.Size = new System.Drawing.Size(351, 24);
            this.cbexam.TabIndex = 7;
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(60, 672);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(290, 102);
            this.btnback.TabIndex = 8;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // btnsubmit
            // 
            this.btnsubmit.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnsubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsubmit.Location = new System.Drawing.Point(755, 643);
            this.btnsubmit.Name = "btnsubmit";
            this.btnsubmit.Size = new System.Drawing.Size(284, 102);
            this.btnsubmit.TabIndex = 9;
            this.btnsubmit.Text = "SUBMIT";
            this.btnsubmit.UseVisualStyleBackColor = false;
            this.btnsubmit.Click += new System.EventHandler(this.btnsubmit_Click);
            // 
            // Frmexamresults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = global::EXAM_PROJECT_1.Properties.Resources.project_picture_16;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.btnsubmit);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.cbexam);
            this.Controls.Add(this.cbyear);
            this.Controls.Add(this.txtindex);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Frmexamresults";
            this.Text = "EXAM";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtindex;
        private System.Windows.Forms.ComboBox cbyear;
        private System.Windows.Forms.ComboBox cbexam;
        private System.Windows.Forms.Button btnback;
        private System.Windows.Forms.Button btnsubmit;
    }
}