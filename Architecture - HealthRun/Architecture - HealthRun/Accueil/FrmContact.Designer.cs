namespace Architecture___HealthRun
{
    partial class FrmContact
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmContact));
            this.lbl_questions = new System.Windows.Forms.Label();
            this.lbl_ = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_questions
            // 
            this.lbl_questions.AutoSize = true;
            this.lbl_questions.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbl_questions.Location = new System.Drawing.Point(14, 215);
            this.lbl_questions.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_questions.Name = "lbl_questions";
            this.lbl_questions.Size = new System.Drawing.Size(361, 225);
            this.lbl_questions.TabIndex = 0;
            this.lbl_questions.Text = "\r\nPar mail :  \r\n- HEALTHRUN@INFO.CH\r\n\r\nEn venant directement sur place :\r\n-  550 " +
    "RUE DE GENÈVE - 1202 Genève\r\n\r\nPar téléphone au :\r\n- 022.222.22.22";
            this.lbl_questions.Click += new System.EventHandler(this.lbl_questions_Click);
            // 
            // lbl_
            // 
            this.lbl_.AutoSize = true;
            this.lbl_.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbl_.Location = new System.Drawing.Point(12, 9);
            this.lbl_.Name = "lbl_";
            this.lbl_.Size = new System.Drawing.Size(363, 200);
            this.lbl_.TabIndex = 1;
            this.lbl_.Text = resources.GetString("lbl_.Text");
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = global::Architecture___HealthRun.Properties.Resources.LogoHealthRun;
            this.pictureBox1.Location = new System.Drawing.Point(459, 234);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(426, 327);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // FrmContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lbl_);
            this.Controls.Add(this.lbl_questions);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmContact";
            this.Text = "FrmContact";
            this.Load += new System.EventHandler(this.FrmContact_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_questions;
        private System.Windows.Forms.Label lbl_;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}