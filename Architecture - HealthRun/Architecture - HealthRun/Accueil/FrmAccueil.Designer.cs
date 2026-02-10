namespace Architecture___HealthRun
{
    partial class FrmAccueil
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.mns_accueil = new System.Windows.Forms.MenuStrip();
            this.tsmi_accueil = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_fonctionnalite = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_tarifs = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_FAQ = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_contact = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_resolution = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_900x600 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_1050x700 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_1200x720 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_mon_compte = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_deconnecter = new System.Windows.Forms.ToolStripMenuItem();
            this.pic_logo = new System.Windows.Forms.PictureBox();
            this.mns_accueil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).BeginInit();
            this.SuspendLayout();
            // 
            // mns_accueil
            // 
            this.mns_accueil.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mns_accueil.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_accueil,
            this.tsmi_fonctionnalite,
            this.tsmi_tarifs,
            this.tsmi_FAQ,
            this.tsmi_contact,
            this.tsmi_resolution,
            this.tsmi_mon_compte,
            this.tsmi_deconnecter});
            this.mns_accueil.Location = new System.Drawing.Point(0, 0);
            this.mns_accueil.Name = "mns_accueil";
            this.mns_accueil.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.mns_accueil.Size = new System.Drawing.Size(884, 24);
            this.mns_accueil.TabIndex = 2;
            this.mns_accueil.Text = "menuStrip1";
            // 
            // tsmi_accueil
            // 
            this.tsmi_accueil.Name = "tsmi_accueil";
            this.tsmi_accueil.Size = new System.Drawing.Size(58, 20);
            this.tsmi_accueil.Text = "Accueil";
            this.tsmi_accueil.Click += new System.EventHandler(this.tsmi_accueil_Click);
            // 
            // tsmi_fonctionnalite
            // 
            this.tsmi_fonctionnalite.Name = "tsmi_fonctionnalite";
            this.tsmi_fonctionnalite.Size = new System.Drawing.Size(100, 20);
            this.tsmi_fonctionnalite.Text = "Fonctionnalités";
            this.tsmi_fonctionnalite.Click += new System.EventHandler(this.tsmi_fonctionnalite_Click);
            // 
            // tsmi_tarifs
            // 
            this.tsmi_tarifs.Name = "tsmi_tarifs";
            this.tsmi_tarifs.Size = new System.Drawing.Size(46, 20);
            this.tsmi_tarifs.Text = "Tarifs";
            this.tsmi_tarifs.Click += new System.EventHandler(this.tsmi_tarifs_Click);
            // 
            // tsmi_FAQ
            // 
            this.tsmi_FAQ.Name = "tsmi_FAQ";
            this.tsmi_FAQ.Size = new System.Drawing.Size(41, 20);
            this.tsmi_FAQ.Text = "FAQ";
            this.tsmi_FAQ.Click += new System.EventHandler(this.tsmi_FAQ_Click);
            // 
            // tsmi_contact
            // 
            this.tsmi_contact.Name = "tsmi_contact";
            this.tsmi_contact.Size = new System.Drawing.Size(61, 20);
            this.tsmi_contact.Text = "Contact";
            this.tsmi_contact.Click += new System.EventHandler(this.tsmi_contact_Click);
            // 
            // tsmi_resolution
            // 
            this.tsmi_resolution.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_900x600,
            this.tsmi_1050x700,
            this.tsmi_1200x720});
            this.tsmi_resolution.Name = "tsmi_resolution";
            this.tsmi_resolution.Size = new System.Drawing.Size(75, 20);
            this.tsmi_resolution.Text = "Résolution";
            // 
            // tsmi_900x600
            // 
            this.tsmi_900x600.Name = "tsmi_900x600";
            this.tsmi_900x600.Size = new System.Drawing.Size(122, 22);
            this.tsmi_900x600.Text = "900x600";
            this.tsmi_900x600.Click += new System.EventHandler(this.tsmi_900x600_Click);
            // 
            // tsmi_1050x700
            // 
            this.tsmi_1050x700.Name = "tsmi_1050x700";
            this.tsmi_1050x700.Size = new System.Drawing.Size(122, 22);
            this.tsmi_1050x700.Text = "1050x700";
            this.tsmi_1050x700.Click += new System.EventHandler(this.tsmi_1050x700_Click);
            // 
            // tsmi_1200x720
            // 
            this.tsmi_1200x720.Name = "tsmi_1200x720";
            this.tsmi_1200x720.Size = new System.Drawing.Size(122, 22);
            this.tsmi_1200x720.Text = "1200x720";
            this.tsmi_1200x720.Click += new System.EventHandler(this.tsmi_1200x720_Click);
            // 
            // tsmi_mon_compte
            // 
            this.tsmi_mon_compte.Name = "tsmi_mon_compte";
            this.tsmi_mon_compte.Size = new System.Drawing.Size(88, 20);
            this.tsmi_mon_compte.Text = "Mon compte";
            this.tsmi_mon_compte.Click += new System.EventHandler(this.tsmi_mon_compte_Click);
            // 
            // tsmi_deconnecter
            // 
            this.tsmi_deconnecter.Name = "tsmi_deconnecter";
            this.tsmi_deconnecter.Size = new System.Drawing.Size(100, 20);
            this.tsmi_deconnecter.Text = "Se déconnecter";
            this.tsmi_deconnecter.Click += new System.EventHandler(this.tsmi_deconnecter_Click);
            // 
            // pic_logo
            // 
            this.pic_logo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pic_logo.Image = global::Architecture___HealthRun.Properties.Resources.bienvenueHR;
            this.pic_logo.Location = new System.Drawing.Point(146, 81);
            this.pic_logo.Margin = new System.Windows.Forms.Padding(2);
            this.pic_logo.Name = "pic_logo";
            this.pic_logo.Size = new System.Drawing.Size(565, 399);
            this.pic_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_logo.TabIndex = 4;
            this.pic_logo.TabStop = false;
            // 
            // FrmAccueil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.pic_logo);
            this.Controls.Add(this.mns_accueil);
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FrmAccueil";
            this.Text = "FrmAccueil";
            this.Load += new System.EventHandler(this.FrmAccueil_Load);
            this.mns_accueil.ResumeLayout(false);
            this.mns_accueil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip mns_accueil;
        private System.Windows.Forms.ToolStripMenuItem tsmi_accueil;
        private System.Windows.Forms.ToolStripMenuItem tsmi_fonctionnalite;
        private System.Windows.Forms.ToolStripMenuItem tsmi_tarifs;
        private System.Windows.Forms.ToolStripMenuItem tsmi_FAQ;
        private System.Windows.Forms.ToolStripMenuItem tsmi_contact;
        private System.Windows.Forms.ToolStripMenuItem tsmi_deconnecter;
        private System.Windows.Forms.ToolStripMenuItem tsmi_resolution;
        private System.Windows.Forms.ToolStripMenuItem tsmi_900x600;
        private System.Windows.Forms.ToolStripMenuItem tsmi_1050x700;
        private System.Windows.Forms.ToolStripMenuItem tsmi_1200x720;
        private System.Windows.Forms.PictureBox pic_logo;
        private System.Windows.Forms.ToolStripMenuItem tsmi_mon_compte;
    }
}

