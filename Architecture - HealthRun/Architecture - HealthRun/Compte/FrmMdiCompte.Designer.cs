namespace Architecture___HealthRun
{
    partial class FrmMdiCompte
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmi_accueil = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_progression = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_objectifs = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_plans = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_commentaires = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_paiements = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_resolution = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_900x600 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_1050x700 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_1200x700 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmi_mon_compte = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_accueil,
            this.tsmi_progression,
            this.tsmi_objectifs,
            this.tsmi_plans,
            this.tsmi_commentaires,
            this.tsmi_paiements,
            this.tsmi_resolution,
            this.tsmi_mon_compte});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(884, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "mns_compte";
            // 
            // tsmi_accueil
            // 
            this.tsmi_accueil.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_accueil.Name = "tsmi_accueil";
            this.tsmi_accueil.Size = new System.Drawing.Size(63, 20);
            this.tsmi_accueil.Text = "Accueil";
            this.tsmi_accueil.Click += new System.EventHandler(this.tsmi_accueil_Click);
            // 
            // tsmi_progression
            // 
            this.tsmi_progression.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_progression.Name = "tsmi_progression";
            this.tsmi_progression.Size = new System.Drawing.Size(99, 20);
            this.tsmi_progression.Text = "Progressions";
            this.tsmi_progression.Click += new System.EventHandler(this.ProgressionToolStripMenuItem_Click);
            // 
            // tsmi_objectifs
            // 
            this.tsmi_objectifs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_objectifs.Name = "tsmi_objectifs";
            this.tsmi_objectifs.Size = new System.Drawing.Size(71, 20);
            this.tsmi_objectifs.Text = "Objectifs";
            this.tsmi_objectifs.Click += new System.EventHandler(this.objectifsToolStripMenuItem_Click);
            // 
            // tsmi_plans
            // 
            this.tsmi_plans.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_plans.Name = "tsmi_plans";
            this.tsmi_plans.Size = new System.Drawing.Size(53, 20);
            this.tsmi_plans.Text = "Plans";
            this.tsmi_plans.Click += new System.EventHandler(this.plansToolStripMenuItem_Click);
            // 
            // tsmi_commentaires
            // 
            this.tsmi_commentaires.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_commentaires.Name = "tsmi_commentaires";
            this.tsmi_commentaires.Size = new System.Drawing.Size(106, 20);
            this.tsmi_commentaires.Text = "Commentaires";
            this.tsmi_commentaires.Click += new System.EventHandler(this.commentairesToolStripMenuItem_Click);
            // 
            // tsmi_paiements
            // 
            this.tsmi_paiements.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_paiements.Name = "tsmi_paiements";
            this.tsmi_paiements.Size = new System.Drawing.Size(83, 20);
            this.tsmi_paiements.Text = "Paiements";
            this.tsmi_paiements.Click += new System.EventHandler(this.paiementsToolStripMenuItem_Click);
            // 
            // tsmi_resolution
            // 
            this.tsmi_resolution.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_900x600,
            this.tsmi_1050x700,
            this.tsmi_1200x700});
            this.tsmi_resolution.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_resolution.Name = "tsmi_resolution";
            this.tsmi_resolution.Size = new System.Drawing.Size(83, 20);
            this.tsmi_resolution.Text = "Résolution";
            // 
            // tsmi_900x600
            // 
            this.tsmi_900x600.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_900x600.Name = "tsmi_900x600";
            this.tsmi_900x600.Size = new System.Drawing.Size(129, 22);
            this.tsmi_900x600.Text = "900x600";
            this.tsmi_900x600.Click += new System.EventHandler(this.tsmi_900x600_Click);
            // 
            // tsmi_1050x700
            // 
            this.tsmi_1050x700.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_1050x700.Name = "tsmi_1050x700";
            this.tsmi_1050x700.Size = new System.Drawing.Size(129, 22);
            this.tsmi_1050x700.Text = "1050x700";
            this.tsmi_1050x700.Click += new System.EventHandler(this.tsmi_1050x700_Click);
            // 
            // tsmi_1200x700
            // 
            this.tsmi_1200x700.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_1200x700.Name = "tsmi_1200x700";
            this.tsmi_1200x700.Size = new System.Drawing.Size(129, 22);
            this.tsmi_1200x700.Text = "1200x700";
            this.tsmi_1200x700.Click += new System.EventHandler(this.tsmi_1200x700_Click);
            // 
            // tsmi_mon_compte
            // 
            this.tsmi_mon_compte.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tsmi_mon_compte.Name = "tsmi_mon_compte";
            this.tsmi_mon_compte.Size = new System.Drawing.Size(93, 20);
            this.tsmi_mon_compte.Text = "Mon compte";
            this.tsmi_mon_compte.Click += new System.EventHandler(this.monCompteToolStripMenuItem_Click);
            // 
            // FrmMdiCompte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "FrmMdiCompte";
            this.Text = "FrmMdiCompte";
            this.Load += new System.EventHandler(this.FrmMonCompte_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmi_accueil;
        private System.Windows.Forms.ToolStripMenuItem tsmi_progression;
        private System.Windows.Forms.ToolStripMenuItem tsmi_objectifs;
        private System.Windows.Forms.ToolStripMenuItem tsmi_plans;
        private System.Windows.Forms.ToolStripMenuItem tsmi_commentaires;
        private System.Windows.Forms.ToolStripMenuItem tsmi_mon_compte;
        private System.Windows.Forms.ToolStripMenuItem tsmi_paiements;
        private System.Windows.Forms.ToolStripMenuItem tsmi_resolution;
        private System.Windows.Forms.ToolStripMenuItem tsmi_900x600;
        private System.Windows.Forms.ToolStripMenuItem tsmi_1050x700;
        private System.Windows.Forms.ToolStripMenuItem tsmi_1200x700;
    }
}