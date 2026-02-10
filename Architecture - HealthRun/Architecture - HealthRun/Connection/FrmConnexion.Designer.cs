namespace Architecture___HealthRun
{
    partial class FrmConnexion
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
            this.btn_connexion = new System.Windows.Forms.Button();
            this.lbl_utilisateur = new System.Windows.Forms.Label();
            this.lbl_mdp = new System.Windows.Forms.Label();
            this.txt_utilisateur = new System.Windows.Forms.TextBox();
            this.txt_mdp = new System.Windows.Forms.TextBox();
            this.lbl_pas_compte = new System.Windows.Forms.Label();
            this.btn_creation_compte = new System.Windows.Forms.Button();
            this.llb_invite = new System.Windows.Forms.LinkLabel();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_connexion
            // 
            this.btn_connexion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_connexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_connexion.Location = new System.Drawing.Point(176, 122);
            this.btn_connexion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_connexion.Name = "btn_connexion";
            this.btn_connexion.Size = new System.Drawing.Size(130, 43);
            this.btn_connexion.TabIndex = 0;
            this.btn_connexion.Text = "Connexion";
            this.btn_connexion.UseVisualStyleBackColor = true;
            this.btn_connexion.Click += new System.EventHandler(this.btn_connexion_Click);
            // 
            // lbl_utilisateur
            // 
            this.lbl_utilisateur.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_utilisateur.AutoSize = true;
            this.lbl_utilisateur.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_utilisateur.Location = new System.Drawing.Point(52, 64);
            this.lbl_utilisateur.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_utilisateur.Name = "lbl_utilisateur";
            this.lbl_utilisateur.Size = new System.Drawing.Size(121, 17);
            this.lbl_utilisateur.TabIndex = 1;
            this.lbl_utilisateur.Text = "Nom d\'utilisateur :";
            // 
            // lbl_mdp
            // 
            this.lbl_mdp.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_mdp.AutoSize = true;
            this.lbl_mdp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_mdp.Location = new System.Drawing.Point(52, 101);
            this.lbl_mdp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_mdp.Name = "lbl_mdp";
            this.lbl_mdp.Size = new System.Drawing.Size(102, 17);
            this.lbl_mdp.TabIndex = 2;
            this.lbl_mdp.Text = "Mot de Passe: ";
            // 
            // txt_utilisateur
            // 
            this.txt_utilisateur.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_utilisateur.Location = new System.Drawing.Point(177, 64);
            this.txt_utilisateur.Margin = new System.Windows.Forms.Padding(2);
            this.txt_utilisateur.Name = "txt_utilisateur";
            this.txt_utilisateur.Size = new System.Drawing.Size(83, 20);
            this.txt_utilisateur.TabIndex = 3;
            this.txt_utilisateur.Text = "1";
            // 
            // txt_mdp
            // 
            this.txt_mdp.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_mdp.Location = new System.Drawing.Point(177, 98);
            this.txt_mdp.Margin = new System.Windows.Forms.Padding(2);
            this.txt_mdp.Name = "txt_mdp";
            this.txt_mdp.Size = new System.Drawing.Size(83, 20);
            this.txt_mdp.TabIndex = 4;
            this.txt_mdp.Text = "1";
            // 
            // lbl_pas_compte
            // 
            this.lbl_pas_compte.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_pas_compte.AutoSize = true;
            this.lbl_pas_compte.Location = new System.Drawing.Point(175, 193);
            this.lbl_pas_compte.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_pas_compte.Name = "lbl_pas_compte";
            this.lbl_pas_compte.Size = new System.Drawing.Size(147, 13);
            this.lbl_pas_compte.TabIndex = 6;
            this.lbl_pas_compte.Text = "Vous n\'avez pas de compte ?";
            // 
            // btn_creation_compte
            // 
            this.btn_creation_compte.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_creation_compte.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_creation_compte.Location = new System.Drawing.Point(177, 208);
            this.btn_creation_compte.Margin = new System.Windows.Forms.Padding(2);
            this.btn_creation_compte.Name = "btn_creation_compte";
            this.btn_creation_compte.Size = new System.Drawing.Size(130, 41);
            this.btn_creation_compte.TabIndex = 7;
            this.btn_creation_compte.Text = "Créer un compte";
            this.btn_creation_compte.UseVisualStyleBackColor = true;
            this.btn_creation_compte.Click += new System.EventHandler(this.btn_creation_compte_Click);
            // 
            // llb_invite
            // 
            this.llb_invite.AutoSize = true;
            this.llb_invite.Location = new System.Drawing.Point(174, 266);
            this.llb_invite.Name = "llb_invite";
            this.llb_invite.Size = new System.Drawing.Size(130, 13);
            this.llb_invite.TabIndex = 8;
            this.llb_invite.TabStop = true;
            this.llb_invite.Text = "Continuer en tant qu\'invité";
            this.llb_invite.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llb_invite_LinkClicked);
            // 
            // pic_logo
            // 
            this.pic_logo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pic_logo.Image = global::Architecture___HealthRun.Properties.Resources.LogoHealthRun;
            this.pic_logo.Location = new System.Drawing.Point(-1, 208);
            this.pic_logo.Margin = new System.Windows.Forms.Padding(2);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(127, 113);
            this.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_logo.TabIndex = 9;
            this.pic_logo.TabStop = false;
            // 
            // FrmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 315);
            this.Controls.Add(this.llb_invite);
            this.Controls.Add(this.btn_creation_compte);
            this.Controls.Add(this.lbl_pas_compte);
            this.Controls.Add(this.txt_mdp);
            this.Controls.Add(this.txt_utilisateur);
            this.Controls.Add(this.lbl_mdp);
            this.Controls.Add(this.lbl_utilisateur);
            this.Controls.Add(this.btn_connexion);
            this.Controls.Add(this.pic_logo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(498, 354);
            this.MinimumSize = new System.Drawing.Size(498, 354);
            this.Name = "FrmConnexion";
            this.Text = "FrmConnexion";
            this.Load += new System.EventHandler(this.FrmConnexion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_connexion;
        private System.Windows.Forms.Label lbl_utilisateur;
        private System.Windows.Forms.Label lbl_mdp;
        private System.Windows.Forms.TextBox txt_utilisateur;
        private System.Windows.Forms.TextBox txt_mdp;
        private System.Windows.Forms.Label lbl_pas_compte;
        private System.Windows.Forms.Button btn_creation_compte;
        private System.Windows.Forms.LinkLabel llb_invite;
        private System.Windows.Forms.PictureBox pic_logo;
    }
}