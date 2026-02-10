namespace Architecture___HealthRun
{
    partial class FrmCreationCompte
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
            this.lbl_nom = new System.Windows.Forms.Label();
            this.lbl_telephone = new System.Windows.Forms.Label();
            this.lbl_mail = new System.Windows.Forms.Label();
            this.lbl_prenom = new System.Windows.Forms.Label();
            this.lbl_niv_fit = new System.Windows.Forms.Label();
            this.ckl_niv_fit = new System.Windows.Forms.CheckedListBox();
            this.txt_nom = new System.Windows.Forms.TextBox();
            this.txt_tel = new System.Windows.Forms.TextBox();
            this.txt_mail = new System.Windows.Forms.TextBox();
            this.txt_prenom = new System.Windows.Forms.TextBox();
            this.btn_creer = new System.Windows.Forms.Button();
            this.lbl_mdp = new System.Windows.Forms.Label();
            this.txt_mdp = new System.Windows.Forms.TextBox();
            this.lbl_confirmer_mdp = new System.Windows.Forms.Label();
            this.txt_confirmer_mdp = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lbl_nom
            // 
            this.lbl_nom.AutoSize = true;
            this.lbl_nom.Location = new System.Drawing.Point(8, 13);
            this.lbl_nom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_nom.Name = "lbl_nom";
            this.lbl_nom.Size = new System.Drawing.Size(35, 13);
            this.lbl_nom.TabIndex = 0;
            this.lbl_nom.Text = "Nom :";
            // 
            // lbl_telephone
            // 
            this.lbl_telephone.AutoSize = true;
            this.lbl_telephone.Location = new System.Drawing.Point(8, 86);
            this.lbl_telephone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_telephone.Name = "lbl_telephone";
            this.lbl_telephone.Size = new System.Drawing.Size(64, 13);
            this.lbl_telephone.TabIndex = 1;
            this.lbl_telephone.Text = "Téléphone :";
            // 
            // lbl_mail
            // 
            this.lbl_mail.AutoSize = true;
            this.lbl_mail.Location = new System.Drawing.Point(8, 62);
            this.lbl_mail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_mail.Name = "lbl_mail";
            this.lbl_mail.Size = new System.Drawing.Size(32, 13);
            this.lbl_mail.TabIndex = 2;
            this.lbl_mail.Text = "Mail :";
            // 
            // lbl_prenom
            // 
            this.lbl_prenom.AutoSize = true;
            this.lbl_prenom.Location = new System.Drawing.Point(8, 37);
            this.lbl_prenom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_prenom.Name = "lbl_prenom";
            this.lbl_prenom.Size = new System.Drawing.Size(49, 13);
            this.lbl_prenom.TabIndex = 3;
            this.lbl_prenom.Text = "Prénom :";
            // 
            // lbl_niv_fit
            // 
            this.lbl_niv_fit.AutoSize = true;
            this.lbl_niv_fit.Location = new System.Drawing.Point(8, 162);
            this.lbl_niv_fit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_niv_fit.Name = "lbl_niv_fit";
            this.lbl_niv_fit.Size = new System.Drawing.Size(95, 13);
            this.lbl_niv_fit.TabIndex = 4;
            this.lbl_niv_fit.Text = "Niveau de fitness :";
            // 
            // ckl_niv_fit
            // 
            this.ckl_niv_fit.FormattingEnabled = true;
            this.ckl_niv_fit.Items.AddRange(new object[] {
            "Débutant",
            "Intermédiaire",
            "Sportif confirmé"});
            this.ckl_niv_fit.Location = new System.Drawing.Point(148, 162);
            this.ckl_niv_fit.Margin = new System.Windows.Forms.Padding(2);
            this.ckl_niv_fit.Name = "ckl_niv_fit";
            this.ckl_niv_fit.Size = new System.Drawing.Size(128, 64);
            this.ckl_niv_fit.TabIndex = 5;
            // 
            // txt_nom
            // 
            this.txt_nom.Location = new System.Drawing.Point(148, 6);
            this.txt_nom.Margin = new System.Windows.Forms.Padding(2);
            this.txt_nom.Name = "txt_nom";
            this.txt_nom.Size = new System.Drawing.Size(128, 20);
            this.txt_nom.TabIndex = 6;
            // 
            // txt_tel
            // 
            this.txt_tel.Location = new System.Drawing.Point(148, 79);
            this.txt_tel.Margin = new System.Windows.Forms.Padding(2);
            this.txt_tel.Name = "txt_tel";
            this.txt_tel.Size = new System.Drawing.Size(128, 20);
            this.txt_tel.TabIndex = 7;
            // 
            // txt_mail
            // 
            this.txt_mail.Location = new System.Drawing.Point(148, 54);
            this.txt_mail.Margin = new System.Windows.Forms.Padding(2);
            this.txt_mail.Name = "txt_mail";
            this.txt_mail.Size = new System.Drawing.Size(128, 20);
            this.txt_mail.TabIndex = 8;
            // 
            // txt_prenom
            // 
            this.txt_prenom.Location = new System.Drawing.Point(148, 30);
            this.txt_prenom.Margin = new System.Windows.Forms.Padding(2);
            this.txt_prenom.Name = "txt_prenom";
            this.txt_prenom.Size = new System.Drawing.Size(128, 20);
            this.txt_prenom.TabIndex = 9;
            // 
            // btn_creer
            // 
            this.btn_creer.Location = new System.Drawing.Point(11, 221);
            this.btn_creer.Margin = new System.Windows.Forms.Padding(2);
            this.btn_creer.Name = "btn_creer";
            this.btn_creer.Size = new System.Drawing.Size(56, 19);
            this.btn_creer.TabIndex = 10;
            this.btn_creer.Text = "Créer";
            this.btn_creer.UseVisualStyleBackColor = true;
            this.btn_creer.Click += new System.EventHandler(this.btn_creer_Click);
            // 
            // lbl_mdp
            // 
            this.lbl_mdp.AutoSize = true;
            this.lbl_mdp.Location = new System.Drawing.Point(8, 110);
            this.lbl_mdp.Name = "lbl_mdp";
            this.lbl_mdp.Size = new System.Drawing.Size(77, 13);
            this.lbl_mdp.TabIndex = 11;
            this.lbl_mdp.Text = "Mot de passe :";
            // 
            // txt_mdp
            // 
            this.txt_mdp.Location = new System.Drawing.Point(148, 103);
            this.txt_mdp.Margin = new System.Windows.Forms.Padding(2);
            this.txt_mdp.Name = "txt_mdp";
            this.txt_mdp.Size = new System.Drawing.Size(128, 20);
            this.txt_mdp.TabIndex = 12;
            // 
            // lbl_confirmer_mdp
            // 
            this.lbl_confirmer_mdp.AutoSize = true;
            this.lbl_confirmer_mdp.Location = new System.Drawing.Point(8, 133);
            this.lbl_confirmer_mdp.Name = "lbl_confirmer_mdp";
            this.lbl_confirmer_mdp.Size = new System.Drawing.Size(123, 13);
            this.lbl_confirmer_mdp.TabIndex = 13;
            this.lbl_confirmer_mdp.Text = "Confirmer mot de passe :";
            // 
            // txt_confirmer_mdp
            // 
            this.txt_confirmer_mdp.Location = new System.Drawing.Point(148, 130);
            this.txt_confirmer_mdp.Margin = new System.Windows.Forms.Padding(2);
            this.txt_confirmer_mdp.Name = "txt_confirmer_mdp";
            this.txt_confirmer_mdp.Size = new System.Drawing.Size(128, 20);
            this.txt_confirmer_mdp.TabIndex = 14;
            // 
            // FrmCreationCompte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(305, 251);
            this.Controls.Add(this.txt_confirmer_mdp);
            this.Controls.Add(this.lbl_confirmer_mdp);
            this.Controls.Add(this.txt_mdp);
            this.Controls.Add(this.lbl_mdp);
            this.Controls.Add(this.btn_creer);
            this.Controls.Add(this.txt_prenom);
            this.Controls.Add(this.txt_mail);
            this.Controls.Add(this.txt_tel);
            this.Controls.Add(this.txt_nom);
            this.Controls.Add(this.ckl_niv_fit);
            this.Controls.Add(this.lbl_niv_fit);
            this.Controls.Add(this.lbl_prenom);
            this.Controls.Add(this.lbl_mail);
            this.Controls.Add(this.lbl_telephone);
            this.Controls.Add(this.lbl_nom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(321, 290);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(321, 290);
            this.Name = "FrmCreationCompte";
            this.Text = "FrmCreationCompte";
            this.Load += new System.EventHandler(this.FrmCreationCompte_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_nom;
        private System.Windows.Forms.Label lbl_telephone;
        private System.Windows.Forms.Label lbl_mail;
        private System.Windows.Forms.Label lbl_prenom;
        private System.Windows.Forms.Label lbl_niv_fit;
        private System.Windows.Forms.CheckedListBox ckl_niv_fit;
        private System.Windows.Forms.TextBox txt_nom;
        private System.Windows.Forms.TextBox txt_tel;
        private System.Windows.Forms.TextBox txt_mail;
        private System.Windows.Forms.TextBox txt_prenom;
        private System.Windows.Forms.Button btn_creer;
        private System.Windows.Forms.Label lbl_mdp;
        private System.Windows.Forms.TextBox txt_mdp;
        private System.Windows.Forms.Label lbl_confirmer_mdp;
        private System.Windows.Forms.TextBox txt_confirmer_mdp;
    }
}