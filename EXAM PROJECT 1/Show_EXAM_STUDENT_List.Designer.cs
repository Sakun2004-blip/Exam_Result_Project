namespace EXAM_PROJECT_1
{
    partial class FrmShow_EXAM_STUDENT_List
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbyear = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnshow = new System.Windows.Forms.Button();
            this.cbexamtype = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 22.2F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(607, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(514, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "SHOW EXAM STUDENT\'S LIST";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::EXAM_PROJECT_1.Properties.Resources.logo15;
            this.pictureBox1.Location = new System.Drawing.Point(722, 110);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(334, 308);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(532, 463);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "YEAR";
            // 
            // cbyear
            // 
            this.cbyear.FormattingEnabled = true;
            this.cbyear.Items.AddRange(new object[] {
            "2022",
            "2023",
            "2024"});
            this.cbyear.Location = new System.Drawing.Point(601, 463);
            this.cbyear.Name = "cbyear";
            this.cbyear.Size = new System.Drawing.Size(121, 24);
            this.cbyear.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(962, 470);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "EXAM TYPE";
            // 
            // btnshow
            // 
            this.btnshow.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnshow.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnshow.Location = new System.Drawing.Point(792, 549);
            this.btnshow.Name = "btnshow";
            this.btnshow.Size = new System.Drawing.Size(238, 83);
            this.btnshow.TabIndex = 6;
            this.btnshow.Text = "SHOW";
            this.btnshow.UseVisualStyleBackColor = false;
            // 
            // cbexamtype
            // 
            this.cbexamtype.FormattingEnabled = true;
            this.cbexamtype.Items.AddRange(new object[] {
            "GRADE 5 SCHOLARSHIP EXAMINATION",
            "G.C.E O/L EXAMINATION",
            "G.C.E A/L EXAMINATION"});
            this.cbexamtype.Location = new System.Drawing.Point(1090, 467);
            this.cbexamtype.Name = "cbexamtype";
            this.cbexamtype.Size = new System.Drawing.Size(263, 24);
            this.cbexamtype.TabIndex = 7;
            // 
            // FrmShow_EXAM_STUDENT_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.cbexamtype);
            this.Controls.Add(this.btnshow);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbyear);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "FrmShow_EXAM_STUDENT_List";
            this.Text = "Show_EXAM_STUDENT_List";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbyear;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnshow;
        private System.Windows.Forms.ComboBox cbexamtype;
    }
}