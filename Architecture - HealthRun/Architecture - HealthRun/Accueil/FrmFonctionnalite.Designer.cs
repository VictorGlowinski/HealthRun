namespace Architecture___HealthRun
{
    partial class FrmFonctionnalite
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmFonctionnalite));
            this.lbl_HealthRun = new System.Windows.Forms.Label();
            this.lbl_description_HR = new System.Windows.Forms.Label();
            this.lbl_mots_accroche = new System.Windows.Forms.Label();
            this.lbl_pourquoi = new System.Windows.Forms.Label();
            this.lbl_arguments = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_HealthRun
            // 
            this.lbl_HealthRun.AutoSize = true;
            this.lbl_HealthRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_HealthRun.Location = new System.Drawing.Point(34, 36);
            this.lbl_HealthRun.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_HealthRun.Name = "lbl_HealthRun";
            this.lbl_HealthRun.Size = new System.Drawing.Size(179, 17);
            this.lbl_HealthRun.TabIndex = 0;
            this.lbl_HealthRun.Text = "Qu\'est ce que HealthRun ?";
            // 
            // lbl_description_HR
            // 
            this.lbl_description_HR.AutoSize = true;
            this.lbl_description_HR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_description_HR.Location = new System.Drawing.Point(34, 68);
            this.lbl_description_HR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_description_HR.Name = "lbl_description_HR";
            this.lbl_description_HR.Size = new System.Drawing.Size(416, 153);
            this.lbl_description_HR.TabIndex = 1;
            this.lbl_description_HR.Text = resources.GetString("lbl_description_HR.Text");
            // 
            // lbl_mots_accroche
            // 
            this.lbl_mots_accroche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_mots_accroche.AutoSize = true;
            this.lbl_mots_accroche.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F);
            this.lbl_mots_accroche.Location = new System.Drawing.Point(597, 55);
            this.lbl_mots_accroche.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_mots_accroche.Name = "lbl_mots_accroche";
            this.lbl_mots_accroche.Size = new System.Drawing.Size(247, 252);
            this.lbl_mots_accroche.TabIndex = 2;
            this.lbl_mots_accroche.Text = "Connectez-vous !\r\n\r\nDécouvrez !\r\n\r\nExercez-vous !\r\n\r\nEvoluez !";
            // 
            // lbl_pourquoi
            // 
            this.lbl_pourquoi.AutoSize = true;
            this.lbl_pourquoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_pourquoi.Location = new System.Drawing.Point(34, 324);
            this.lbl_pourquoi.Name = "lbl_pourquoi";
            this.lbl_pourquoi.Size = new System.Drawing.Size(332, 136);
            this.lbl_pourquoi.TabIndex = 3;
            this.lbl_pourquoi.Text = resources.GetString("lbl_pourquoi.Text");
            // 
            // lbl_arguments
            // 
            this.lbl_arguments.AutoSize = true;
            this.lbl_arguments.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F);
            this.lbl_arguments.Location = new System.Drawing.Point(33, 460);
            this.lbl_arguments.Name = "lbl_arguments";
            this.lbl_arguments.Size = new System.Drawing.Size(628, 22);
            this.lbl_arguments.TabIndex = 4;
            this.lbl_arguments.Text = "Personnalisation  -  Suivi des progrès  -  Accès à des experts  -  Communauté";
            // 
            // FrmFonctionnalite
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(855, 491);
            this.Controls.Add(this.lbl_arguments);
            this.Controls.Add(this.lbl_pourquoi);
            this.Controls.Add(this.lbl_mots_accroche);
            this.Controls.Add(this.lbl_description_HR);
            this.Controls.Add(this.lbl_HealthRun);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmFonctionnalite";
            this.Text = "FrmFonctionnalite";
            this.Load += new System.EventHandler(this.FrmFonctionnalite_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_HealthRun;
        private System.Windows.Forms.Label lbl_description_HR;
        private System.Windows.Forms.Label lbl_mots_accroche;
        private System.Windows.Forms.Label lbl_pourquoi;
        private System.Windows.Forms.Label lbl_arguments;
    }
}