namespace Architecture___HealthRun
{
    partial class FrmAjoutComm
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
            this.btn_ajouter = new System.Windows.Forms.Button();
            this.rtx_ajout_comm = new System.Windows.Forms.RichTextBox();
            this.btn_annuler = new System.Windows.Forms.Button();
            this.lbl_diff = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_ajouter
            // 
            this.btn_ajouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_ajouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_ajouter.Location = new System.Drawing.Point(9, 169);
            this.btn_ajouter.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ajouter.Name = "btn_ajouter";
            this.btn_ajouter.Size = new System.Drawing.Size(138, 56);
            this.btn_ajouter.TabIndex = 0;
            this.btn_ajouter.Text = "Ajouter";
            this.btn_ajouter.UseVisualStyleBackColor = true;
            this.btn_ajouter.Click += new System.EventHandler(this.btn_ajouter_Click);
            // 
            // rtx_ajout_comm
            // 
            this.rtx_ajout_comm.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtx_ajout_comm.Location = new System.Drawing.Point(9, 28);
            this.rtx_ajout_comm.Margin = new System.Windows.Forms.Padding(2);
            this.rtx_ajout_comm.Name = "rtx_ajout_comm";
            this.rtx_ajout_comm.Size = new System.Drawing.Size(316, 137);
            this.rtx_ajout_comm.TabIndex = 1;
            this.rtx_ajout_comm.Text = "";
            // 
            // btn_annuler
            // 
            this.btn_annuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_annuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_annuler.Location = new System.Drawing.Point(9, 230);
            this.btn_annuler.Margin = new System.Windows.Forms.Padding(2);
            this.btn_annuler.Name = "btn_annuler";
            this.btn_annuler.Size = new System.Drawing.Size(86, 28);
            this.btn_annuler.TabIndex = 2;
            this.btn_annuler.Text = "Annuler";
            this.btn_annuler.UseVisualStyleBackColor = true;
            this.btn_annuler.Click += new System.EventHandler(this.btn_annuler_Click);
            // 
            // lbl_diff
            // 
            this.lbl_diff.AutoSize = true;
            this.lbl_diff.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_diff.Location = new System.Drawing.Point(6, 9);
            this.lbl_diff.Name = "lbl_diff";
            this.lbl_diff.Size = new System.Drawing.Size(153, 17);
            this.lbl_diff.TabIndex = 3;
            this.lbl_diff.Text = "Difficulté (description) :";
            // 
            // FrmAjoutComm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(336, 267);
            this.Controls.Add(this.lbl_diff);
            this.Controls.Add(this.btn_annuler);
            this.Controls.Add(this.rtx_ajout_comm);
            this.Controls.Add(this.btn_ajouter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(352, 306);
            this.Name = "FrmAjoutComm";
            this.Text = "FrmAjoutComm";
            this.Load += new System.EventHandler(this.FrmAjoutComm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_ajouter;
        private System.Windows.Forms.RichTextBox rtx_ajout_comm;
        private System.Windows.Forms.Button btn_annuler;
        private System.Windows.Forms.Label lbl_diff;
    }
}