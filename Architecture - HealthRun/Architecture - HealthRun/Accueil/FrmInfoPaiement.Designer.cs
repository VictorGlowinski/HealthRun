namespace Architecture___HealthRun.Accueil
{
    partial class FrmInfoPaiement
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
            this.lbl_num_carte = new System.Windows.Forms.Label();
            this.lbl_prenom = new System.Windows.Forms.Label();
            this.lbl_date_expiration = new System.Windows.Forms.Label();
            this.cmb_moyen_paiement = new System.Windows.Forms.ComboBox();
            this.lbl_code = new System.Windows.Forms.Label();
            this.lbl_moyen_paiement = new System.Windows.Forms.Label();
            this.txt_nom = new System.Windows.Forms.TextBox();
            this.txt_prenom = new System.Windows.Forms.TextBox();
            this.txt_num_carte = new System.Windows.Forms.TextBox();
            this.txt_code = new System.Windows.Forms.TextBox();
            this.dtp_expiration = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // lbl_nom
            // 
            this.lbl_nom.AutoSize = true;
            this.lbl_nom.Location = new System.Drawing.Point(12, 42);
            this.lbl_nom.Name = "lbl_nom";
            this.lbl_nom.Size = new System.Drawing.Size(71, 13);
            this.lbl_nom.TabIndex = 0;
            this.lbl_nom.Text = "Nom titulaire :";
            // 
            // lbl_num_carte
            // 
            this.lbl_num_carte.AutoSize = true;
            this.lbl_num_carte.Location = new System.Drawing.Point(12, 105);
            this.lbl_num_carte.Name = "lbl_num_carte";
            this.lbl_num_carte.Size = new System.Drawing.Size(103, 13);
            this.lbl_num_carte.TabIndex = 1;
            this.lbl_num_carte.Text = "Numéro de la carte :";
            // 
            // lbl_prenom
            // 
            this.lbl_prenom.AutoSize = true;
            this.lbl_prenom.Location = new System.Drawing.Point(12, 77);
            this.lbl_prenom.Name = "lbl_prenom";
            this.lbl_prenom.Size = new System.Drawing.Size(85, 13);
            this.lbl_prenom.TabIndex = 2;
            this.lbl_prenom.Text = "Prénom titulaire :";
            // 
            // lbl_date_expiration
            // 
            this.lbl_date_expiration.AutoSize = true;
            this.lbl_date_expiration.Location = new System.Drawing.Point(12, 135);
            this.lbl_date_expiration.Name = "lbl_date_expiration";
            this.lbl_date_expiration.Size = new System.Drawing.Size(92, 13);
            this.lbl_date_expiration.TabIndex = 3;
            this.lbl_date_expiration.Text = "Date d\'expiration :";
            // 
            // cmb_moyen_paiement
            // 
            this.cmb_moyen_paiement.FormattingEnabled = true;
            this.cmb_moyen_paiement.Items.AddRange(new object[] {
            "Visa",
            "Paypal",
            "Mastercard",
            "Twint"});
            this.cmb_moyen_paiement.Location = new System.Drawing.Point(124, 6);
            this.cmb_moyen_paiement.Name = "cmb_moyen_paiement";
            this.cmb_moyen_paiement.Size = new System.Drawing.Size(306, 21);
            this.cmb_moyen_paiement.TabIndex = 4;
            // 
            // lbl_code
            // 
            this.lbl_code.AutoSize = true;
            this.lbl_code.Location = new System.Drawing.Point(12, 167);
            this.lbl_code.Name = "lbl_code";
            this.lbl_code.Size = new System.Drawing.Size(93, 13);
            this.lbl_code.TabIndex = 5;
            this.lbl_code.Text = "Code de sécurité :";
            this.lbl_code.Click += new System.EventHandler(this.label3_Click);
            // 
            // lbl_moyen_paiement
            // 
            this.lbl_moyen_paiement.AutoSize = true;
            this.lbl_moyen_paiement.Location = new System.Drawing.Point(12, 9);
            this.lbl_moyen_paiement.Name = "lbl_moyen_paiement";
            this.lbl_moyen_paiement.Size = new System.Drawing.Size(106, 13);
            this.lbl_moyen_paiement.TabIndex = 6;
            this.lbl_moyen_paiement.Text = "Moyen de paiement :";
            // 
            // txt_nom
            // 
            this.txt_nom.Location = new System.Drawing.Point(124, 39);
            this.txt_nom.Name = "txt_nom";
            this.txt_nom.Size = new System.Drawing.Size(306, 20);
            this.txt_nom.TabIndex = 7;
            // 
            // txt_prenom
            // 
            this.txt_prenom.Location = new System.Drawing.Point(124, 70);
            this.txt_prenom.Name = "txt_prenom";
            this.txt_prenom.Size = new System.Drawing.Size(306, 20);
            this.txt_prenom.TabIndex = 8;
            // 
            // txt_num_carte
            // 
            this.txt_num_carte.Location = new System.Drawing.Point(124, 98);
            this.txt_num_carte.Name = "txt_num_carte";
            this.txt_num_carte.Size = new System.Drawing.Size(306, 20);
            this.txt_num_carte.TabIndex = 9;
            // 
            // txt_code
            // 
            this.txt_code.Location = new System.Drawing.Point(124, 160);
            this.txt_code.Name = "txt_code";
            this.txt_code.Size = new System.Drawing.Size(90, 20);
            this.txt_code.TabIndex = 10;
            // 
            // dtp_expiration
            // 
            this.dtp_expiration.Location = new System.Drawing.Point(124, 128);
            this.dtp_expiration.Name = "dtp_expiration";
            this.dtp_expiration.Size = new System.Drawing.Size(306, 20);
            this.dtp_expiration.TabIndex = 11;
            // 
            // FrmInfoPaiement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(463, 204);
            this.Controls.Add(this.dtp_expiration);
            this.Controls.Add(this.txt_code);
            this.Controls.Add(this.txt_num_carte);
            this.Controls.Add(this.txt_prenom);
            this.Controls.Add(this.txt_nom);
            this.Controls.Add(this.lbl_moyen_paiement);
            this.Controls.Add(this.lbl_code);
            this.Controls.Add(this.cmb_moyen_paiement);
            this.Controls.Add(this.lbl_date_expiration);
            this.Controls.Add(this.lbl_prenom);
            this.Controls.Add(this.lbl_num_carte);
            this.Controls.Add(this.lbl_nom);
            this.MinimumSize = new System.Drawing.Size(479, 243);
            this.Name = "FrmInfoPaiement";
            this.Text = "FrmInfoPaiement";
            this.Load += new System.EventHandler(this.FrmInfoPaiement_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_nom;
        private System.Windows.Forms.Label lbl_num_carte;
        private System.Windows.Forms.Label lbl_prenom;
        private System.Windows.Forms.Label lbl_date_expiration;
        private System.Windows.Forms.ComboBox cmb_moyen_paiement;
        private System.Windows.Forms.Label lbl_code;
        private System.Windows.Forms.Label lbl_moyen_paiement;
        private System.Windows.Forms.TextBox txt_nom;
        private System.Windows.Forms.TextBox txt_prenom;
        private System.Windows.Forms.TextBox txt_num_carte;
        private System.Windows.Forms.TextBox txt_code;
        private System.Windows.Forms.DateTimePicker dtp_expiration;
    }
}