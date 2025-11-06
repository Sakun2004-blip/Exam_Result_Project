namespace EXAM_PROJECT_1
{
    partial class Frmuserchoose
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
            this.btnshowyourresult = new System.Windows.Forms.Button();
            this.btnregisterrecorrection = new System.Windows.Forms.Button();
            this.btnback = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnshowyourresult
            // 
            this.btnshowyourresult.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.btnshowyourresult.Font = new System.Drawing.Font("Microsoft Tai Le", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnshowyourresult.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnshowyourresult.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnshowyourresult.Location = new System.Drawing.Point(416, 203);
            this.btnshowyourresult.Name = "btnshowyourresult";
            this.btnshowyourresult.Size = new System.Drawing.Size(815, 183);
            this.btnshowyourresult.TabIndex = 0;
            this.btnshowyourresult.Text = "SHOW YOUR RESULT";
            this.btnshowyourresult.UseVisualStyleBackColor = false;
            this.btnshowyourresult.Click += new System.EventHandler(this.btnshowyourresult_Click);
            // 
            // btnregisterrecorrection
            // 
            this.btnregisterrecorrection.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.btnregisterrecorrection.Font = new System.Drawing.Font("Microsoft Tai Le", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnregisterrecorrection.Location = new System.Drawing.Point(345, 503);
            this.btnregisterrecorrection.Name = "btnregisterrecorrection";
            this.btnregisterrecorrection.Size = new System.Drawing.Size(957, 190);
            this.btnregisterrecorrection.TabIndex = 1;
            this.btnregisterrecorrection.Text = "REGISTER FOR THE RECORECTION RESULTS";
            this.btnregisterrecorrection.UseVisualStyleBackColor = false;
            this.btnregisterrecorrection.Click += new System.EventHandler(this.btnregisterrecorrection_Click);
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnback.Font = new System.Drawing.Font("Microsoft Tai Le", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.Location = new System.Drawing.Point(733, 792);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(229, 88);
            this.btnback.TabIndex = 2;
            this.btnback.Text = "BACK";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(535, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(593, 62);
            this.label1.TabIndex = 3;
            this.label1.Text = "USER\'S SELECTION";
            // 
            // Frmuserchoose
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HotTrack;
            this.BackgroundImage = global::EXAM_PROJECT_1.Properties.Resources.project_picture_6;
            this.ClientSize = new System.Drawing.Size(1902, 1033);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.btnregisterrecorrection);
            this.Controls.Add(this.btnshowyourresult);
            this.Name = "Frmuserchoose";
            this.Text = "CHOOSE THE SELECTION";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnshowyourresult;
        private System.Windows.Forms.Button btnregisterrecorrection;
        private System.Windows.Forms.Button btnback;
        private System.Windows.Forms.Label label1;
    }
}