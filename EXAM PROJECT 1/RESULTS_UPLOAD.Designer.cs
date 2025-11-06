namespace EXAM_PROJECT_1
{
    partial class Frmexamtypeofresultupload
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
            this.btnscholarship = new System.Windows.Forms.Button();
            this.btnol = new System.Windows.Forms.Button();
            this.btnal = new System.Windows.Forms.Button();
            this.btnback = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(477, -3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(742, 69);
            this.label1.TabIndex = 0;
            this.label1.Text = "RESULT\'S UPLOAD LIST";
            // 
            // btnscholarship
            // 
            this.btnscholarship.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnscholarship.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnscholarship.Location = new System.Drawing.Point(320, 120);
            this.btnscholarship.Name = "btnscholarship";
            this.btnscholarship.Size = new System.Drawing.Size(1131, 138);
            this.btnscholarship.TabIndex = 1;
            this.btnscholarship.Text = "GRADE 5 SCHOLARSHIP EXAMINATION";
            this.btnscholarship.UseVisualStyleBackColor = false;
            this.btnscholarship.Click += new System.EventHandler(this.btnscholarship_Click);
            // 
            // btnol
            // 
            this.btnol.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnol.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnol.Location = new System.Drawing.Point(349, 338);
            this.btnol.Name = "btnol";
            this.btnol.Size = new System.Drawing.Size(1118, 143);
            this.btnol.TabIndex = 2;
            this.btnol.Text = "G.C.E O/L EXAMINATION";
            this.btnol.UseVisualStyleBackColor = false;
            this.btnol.Click += new System.EventHandler(this.btnol_Click);
            // 
            // btnal
            // 
            this.btnal.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnal.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnal.Location = new System.Drawing.Point(375, 567);
            this.btnal.Name = "btnal";
            this.btnal.Size = new System.Drawing.Size(1076, 159);
            this.btnal.TabIndex = 3;
            this.btnal.Text = "G.C.E A/L EXAMINATION";
            this.btnal.UseVisualStyleBackColor = false;
            this.btnal.Click += new System.EventHandler(this.btnal_Click);
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.SystemColors.GrayText;
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(725, 817);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(354, 108);
            this.btnback.TabIndex = 4;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // Frmexamtypeofresultupload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InfoText;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.btnal);
            this.Controls.Add(this.btnol);
            this.Controls.Add(this.btnscholarship);
            this.Controls.Add(this.label1);
            this.Name = "Frmexamtypeofresultupload";
            this.Text = "EXAM TYPE OF RESULTS UPLOAD";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnscholarship;
        private System.Windows.Forms.Button btnol;
        private System.Windows.Forms.Button btnal;
        private System.Windows.Forms.Button btnback;
    }
}