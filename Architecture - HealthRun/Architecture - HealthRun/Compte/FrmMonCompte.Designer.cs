namespace Architecture___HealthRun
{
    partial class FrmMonCompte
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
            this.btn_modifier = new System.Windows.Forms.Button();
            this.txt_nom = new System.Windows.Forms.TextBox();
            this.txt_tel = new System.Windows.Forms.TextBox();
            this.txt_adresse = new System.Windows.Forms.TextBox();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.txt_prenom = new System.Windows.Forms.TextBox();
            this.btn_terminer = new System.Windows.Forms.Button();
            this.lbl_prenom = new System.Windows.Forms.Label();
            this.lbl_tel = new System.Windows.Forms.Label();
            this.lbl_adresse = new System.Windows.Forms.Label();
            this.lbl_email = new System.Windows.Forms.Label();
            this.lbl_nom = new System.Windows.Forms.Label();
            this.lbl_niv_fit = new System.Windows.Forms.Label();
            this.cmb_niv_fit = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btn_modifier
            // 
            this.btn_modifier.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_modifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modifier.Location = new System.Drawing.Point(14, 292);
            this.btn_modifier.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifier.Name = "btn_modifier";
            this.btn_modifier.Size = new System.Drawing.Size(108, 37);
            this.btn_modifier.TabIndex = 1;
            this.btn_modifier.Text = "Modifier";
            this.btn_modifier.UseVisualStyleBackColor = true;
            this.btn_modifier.Click += new System.EventHandler(this.btn_modifier_Click);
            // 
            // txt_nom
            // 
            this.txt_nom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_nom.Location = new System.Drawing.Point(212, 8);
            this.txt_nom.Name = "txt_nom";
            this.txt_nom.ReadOnly = true;
            this.txt_nom.Size = new System.Drawing.Size(359, 20);
            this.txt_nom.TabIndex = 2;
            this.txt_nom.TextChanged += new System.EventHandler(this.btn_modifier_Click);
            // 
            // txt_tel
            // 
            this.txt_tel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_tel.Location = new System.Drawing.Point(212, 138);
            this.txt_tel.Name = "txt_tel";
            this.txt_tel.ReadOnly = true;
            this.txt_tel.Size = new System.Drawing.Size(359, 20);
            this.txt_tel.TabIndex = 4;
            // 
            // txt_adresse
            // 
            this.txt_adresse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_adresse.Location = new System.Drawing.Point(212, 107);
            this.txt_adresse.Name = "txt_adresse";
            this.txt_adresse.ReadOnly = true;
            this.txt_adresse.Size = new System.Drawing.Size(359, 20);
            this.txt_adresse.TabIndex = 5;
            // 
            // txt_email
            // 
            this.txt_email.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_email.Location = new System.Drawing.Point(212, 73);
            this.txt_email.Name = "txt_email";
            this.txt_email.ReadOnly = true;
            this.txt_email.Size = new System.Drawing.Size(359, 20);
            this.txt_email.TabIndex = 6;
            // 
            // txt_prenom
            // 
            this.txt_prenom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_prenom.Location = new System.Drawing.Point(212, 40);
            this.txt_prenom.Name = "txt_prenom";
            this.txt_prenom.ReadOnly = true;
            this.txt_prenom.Size = new System.Drawing.Size(359, 20);
            this.txt_prenom.TabIndex = 7;
            // 
            // btn_terminer
            // 
            this.btn_terminer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_terminer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_terminer.Location = new System.Drawing.Point(212, 303);
            this.btn_terminer.Name = "btn_terminer";
            this.btn_terminer.Size = new System.Drawing.Size(100, 26);
            this.btn_terminer.TabIndex = 8;
            this.btn_terminer.Text = "Terminer";
            this.btn_terminer.UseVisualStyleBackColor = true;
            this.btn_terminer.Visible = false;
            this.btn_terminer.Click += new System.EventHandler(this.btn_terminer_Click);
            // 
            // lbl_prenom
            // 
            this.lbl_prenom.AutoSize = true;
            this.lbl_prenom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_prenom.Location = new System.Drawing.Point(12, 15);
            this.lbl_prenom.Name = "lbl_prenom";
            this.lbl_prenom.Size = new System.Drawing.Size(57, 17);
            this.lbl_prenom.TabIndex = 9;
            this.lbl_prenom.Text = "Prénom";
            // 
            // lbl_tel
            // 
            this.lbl_tel.AutoSize = true;
            this.lbl_tel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_tel.Location = new System.Drawing.Point(11, 139);
            this.lbl_tel.Name = "lbl_tel";
            this.lbl_tel.Size = new System.Drawing.Size(76, 17);
            this.lbl_tel.TabIndex = 10;
            this.lbl_tel.Text = "Téléphone";
            // 
            // lbl_adresse
            // 
            this.lbl_adresse.AutoSize = true;
            this.lbl_adresse.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_adresse.Location = new System.Drawing.Point(12, 110);
            this.lbl_adresse.Name = "lbl_adresse";
            this.lbl_adresse.Size = new System.Drawing.Size(60, 17);
            this.lbl_adresse.TabIndex = 11;
            this.lbl_adresse.Text = "Adresse";
            // 
            // lbl_email
            // 
            this.lbl_email.AutoSize = true;
            this.lbl_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_email.Location = new System.Drawing.Point(12, 76);
            this.lbl_email.Name = "lbl_email";
            this.lbl_email.Size = new System.Drawing.Size(42, 17);
            this.lbl_email.TabIndex = 12;
            this.lbl_email.Text = "Email";
            // 
            // lbl_nom
            // 
            this.lbl_nom.AutoSize = true;
            this.lbl_nom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_nom.Location = new System.Drawing.Point(12, 43);
            this.lbl_nom.Name = "lbl_nom";
            this.lbl_nom.Size = new System.Drawing.Size(37, 17);
            this.lbl_nom.TabIndex = 13;
            this.lbl_nom.Text = "Nom";
            // 
            // lbl_niv_fit
            // 
            this.lbl_niv_fit.AutoSize = true;
            this.lbl_niv_fit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_niv_fit.Location = new System.Drawing.Point(12, 172);
            this.lbl_niv_fit.Name = "lbl_niv_fit";
            this.lbl_niv_fit.Size = new System.Drawing.Size(117, 17);
            this.lbl_niv_fit.TabIndex = 14;
            this.lbl_niv_fit.Text = "Niveau de fitness";
            // 
            // cmb_niv_fit
            // 
            this.cmb_niv_fit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmb_niv_fit.Enabled = false;
            this.cmb_niv_fit.FormattingEnabled = true;
            this.cmb_niv_fit.Items.AddRange(new object[] {
            "Débutant",
            "Intermédiaire",
            "Sportif comfirmé",
            "Autres"});
            this.cmb_niv_fit.Location = new System.Drawing.Point(212, 172);
            this.cmb_niv_fit.Name = "cmb_niv_fit";
            this.cmb_niv_fit.Size = new System.Drawing.Size(359, 21);
            this.cmb_niv_fit.TabIndex = 15;
            // 
            // FrmMonCompte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 340);
            this.Controls.Add(this.cmb_niv_fit);
            this.Controls.Add(this.lbl_niv_fit);
            this.Controls.Add(this.lbl_nom);
            this.Controls.Add(this.lbl_email);
            this.Controls.Add(this.lbl_adresse);
            this.Controls.Add(this.lbl_tel);
            this.Controls.Add(this.lbl_prenom);
            this.Controls.Add(this.btn_terminer);
            this.Controls.Add(this.txt_prenom);
            this.Controls.Add(this.txt_email);
            this.Controls.Add(this.txt_adresse);
            this.Controls.Add(this.txt_tel);
            this.Controls.Add(this.txt_nom);
            this.Controls.Add(this.btn_modifier);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmMonCompte";
            this.Text = "FrmMonCompte";
            this.Load += new System.EventHandler(this.FrmMonCompte_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btn_modifier;
        private System.Windows.Forms.TextBox txt_nom;
        private System.Windows.Forms.TextBox txt_tel;
        private System.Windows.Forms.TextBox txt_adresse;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_prenom;
        private System.Windows.Forms.Button btn_terminer;
        private System.Windows.Forms.Label lbl_prenom;
        private System.Windows.Forms.Label lbl_tel;
        private System.Windows.Forms.Label lbl_adresse;
        private System.Windows.Forms.Label lbl_email;
        private System.Windows.Forms.Label lbl_nom;
        private System.Windows.Forms.Label lbl_niv_fit;
        private System.Windows.Forms.ComboBox cmb_niv_fit;
    }
}