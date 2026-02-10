namespace Architecture___HealthRun
{
    partial class FrmAjoutObjectif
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
            this.lbl_descr_objectif = new System.Windows.Forms.Label();
            this.lbl_debut = new System.Windows.Forms.Label();
            this.lbl_fin = new System.Windows.Forms.Label();
            this.dtp_date_debut = new System.Windows.Forms.DateTimePicker();
            this.dtp_date_fin = new System.Windows.Forms.DateTimePicker();
            this.txt_desc_objectif = new System.Windows.Forms.TextBox();
            this.btn_annuler = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_ajouter
            // 
            this.btn_ajouter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_ajouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ajouter.Location = new System.Drawing.Point(9, 149);
            this.btn_ajouter.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ajouter.Name = "btn_ajouter";
            this.btn_ajouter.Size = new System.Drawing.Size(134, 40);
            this.btn_ajouter.TabIndex = 0;
            this.btn_ajouter.Text = "Ajouter";
            this.btn_ajouter.UseVisualStyleBackColor = true;
            this.btn_ajouter.Click += new System.EventHandler(this.btn_ajouter_Click);
            // 
            // lbl_descr_objectif
            // 
            this.lbl_descr_objectif.AutoSize = true;
            this.lbl_descr_objectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_descr_objectif.Location = new System.Drawing.Point(9, 7);
            this.lbl_descr_objectif.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_descr_objectif.Name = "lbl_descr_objectif";
            this.lbl_descr_objectif.Size = new System.Drawing.Size(152, 16);
            this.lbl_descr_objectif.TabIndex = 1;
            this.lbl_descr_objectif.Text = "Déscription de l\'objectif :";
            // 
            // lbl_debut
            // 
            this.lbl_debut.AutoSize = true;
            this.lbl_debut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_debut.Location = new System.Drawing.Point(9, 75);
            this.lbl_debut.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_debut.Name = "lbl_debut";
            this.lbl_debut.Size = new System.Drawing.Size(98, 16);
            this.lbl_debut.TabIndex = 2;
            this.lbl_debut.Text = "Date de début :";
            // 
            // lbl_fin
            // 
            this.lbl_fin.AutoSize = true;
            this.lbl_fin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fin.Location = new System.Drawing.Point(9, 105);
            this.lbl_fin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_fin.Name = "lbl_fin";
            this.lbl_fin.Size = new System.Drawing.Size(77, 16);
            this.lbl_fin.TabIndex = 3;
            this.lbl_fin.Text = "Date de fin :\r\n";
            // 
            // dtp_date_debut
            // 
            this.dtp_date_debut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp_date_debut.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_date_debut.Location = new System.Drawing.Point(165, 75);
            this.dtp_date_debut.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_date_debut.Name = "dtp_date_debut";
            this.dtp_date_debut.Size = new System.Drawing.Size(242, 22);
            this.dtp_date_debut.TabIndex = 4;
            this.dtp_date_debut.ValueChanged += new System.EventHandler(this.dtp_date_debut_ValueChanged);
            // 
            // dtp_date_fin
            // 
            this.dtp_date_fin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtp_date_fin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_date_fin.Location = new System.Drawing.Point(165, 105);
            this.dtp_date_fin.Margin = new System.Windows.Forms.Padding(2);
            this.dtp_date_fin.Name = "dtp_date_fin";
            this.dtp_date_fin.Size = new System.Drawing.Size(242, 22);
            this.dtp_date_fin.TabIndex = 5;
            // 
            // txt_desc_objectif
            // 
            this.txt_desc_objectif.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_desc_objectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_desc_objectif.Location = new System.Drawing.Point(165, 5);
            this.txt_desc_objectif.Margin = new System.Windows.Forms.Padding(2);
            this.txt_desc_objectif.Multiline = true;
            this.txt_desc_objectif.Name = "txt_desc_objectif";
            this.txt_desc_objectif.Size = new System.Drawing.Size(242, 61);
            this.txt_desc_objectif.TabIndex = 6;
            // 
            // btn_annuler
            // 
            this.btn_annuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_annuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_annuler.Location = new System.Drawing.Point(11, 193);
            this.btn_annuler.Margin = new System.Windows.Forms.Padding(2);
            this.btn_annuler.MinimumSize = new System.Drawing.Size(68, 31);
            this.btn_annuler.Name = "btn_annuler";
            this.btn_annuler.Size = new System.Drawing.Size(68, 31);
            this.btn_annuler.TabIndex = 7;
            this.btn_annuler.Text = "Annuler";
            this.btn_annuler.UseVisualStyleBackColor = true;
            this.btn_annuler.Click += new System.EventHandler(this.button2_Click);
            // 
            // FrmAjoutObjectif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 234);
            this.Controls.Add(this.btn_annuler);
            this.Controls.Add(this.txt_desc_objectif);
            this.Controls.Add(this.dtp_date_fin);
            this.Controls.Add(this.dtp_date_debut);
            this.Controls.Add(this.lbl_fin);
            this.Controls.Add(this.lbl_debut);
            this.Controls.Add(this.lbl_descr_objectif);
            this.Controls.Add(this.btn_ajouter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(431, 273);
            this.Name = "FrmAjoutObjectif";
            this.Text = "FrmAjoutObjectif";
            this.Load += new System.EventHandler(this.FrmAjoutObjectif_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_ajouter;
        private System.Windows.Forms.Label lbl_descr_objectif;
        private System.Windows.Forms.Label lbl_debut;
        private System.Windows.Forms.Label lbl_fin;
        private System.Windows.Forms.DateTimePicker dtp_date_debut;
        private System.Windows.Forms.DateTimePicker dtp_date_fin;
        private System.Windows.Forms.TextBox txt_desc_objectif;
        private System.Windows.Forms.Button btn_annuler;
    }
}