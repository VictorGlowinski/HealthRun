namespace Architecture___HealthRun
{
    partial class FrmPlan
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
            this.dgv_plans = new System.Windows.Forms.DataGridView();
            this.col_nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_debut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_etat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_resilier = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lbl_lst_plans = new System.Windows.Forms.Label();
            this.txt_recherche = new System.Windows.Forms.TextBox();
            this.lbl_recherche = new System.Windows.Forms.Label();
            this.btn_achat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_plans)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_plans
            // 
            this.dgv_plans.AllowUserToAddRows = false;
            this.dgv_plans.AllowUserToDeleteRows = false;
            this.dgv_plans.AllowUserToResizeColumns = false;
            this.dgv_plans.AllowUserToResizeRows = false;
            this.dgv_plans.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_plans.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_plans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_plans.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_nom,
            this.col_debut,
            this.col_fin,
            this.col_etat,
            this.col_type,
            this.col_resilier});
            this.dgv_plans.Location = new System.Drawing.Point(9, 22);
            this.dgv_plans.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_plans.Name = "dgv_plans";
            this.dgv_plans.ReadOnly = true;
            this.dgv_plans.RowHeadersWidth = 51;
            this.dgv_plans.RowTemplate.Height = 24;
            this.dgv_plans.Size = new System.Drawing.Size(661, 300);
            this.dgv_plans.TabIndex = 0;
            this.dgv_plans.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_plans_CellContentClick);
            // 
            // col_nom
            // 
            this.col_nom.HeaderText = "Nom";
            this.col_nom.MinimumWidth = 6;
            this.col_nom.Name = "col_nom";
            this.col_nom.ReadOnly = true;
            // 
            // col_debut
            // 
            this.col_debut.HeaderText = "Debut";
            this.col_debut.MinimumWidth = 6;
            this.col_debut.Name = "col_debut";
            this.col_debut.ReadOnly = true;
            // 
            // col_fin
            // 
            this.col_fin.HeaderText = "Fin";
            this.col_fin.MinimumWidth = 6;
            this.col_fin.Name = "col_fin";
            this.col_fin.ReadOnly = true;
            // 
            // col_etat
            // 
            this.col_etat.HeaderText = "Etat";
            this.col_etat.Name = "col_etat";
            this.col_etat.ReadOnly = true;
            // 
            // col_type
            // 
            this.col_type.HeaderText = "Type";
            this.col_type.Name = "col_type";
            this.col_type.ReadOnly = true;
            // 
            // col_resilier
            // 
            this.col_resilier.HeaderText = "Résilier abonnement";
            this.col_resilier.Name = "col_resilier";
            this.col_resilier.ReadOnly = true;
            // 
            // lbl_lst_plans
            // 
            this.lbl_lst_plans.AutoSize = true;
            this.lbl_lst_plans.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_lst_plans.Location = new System.Drawing.Point(6, 3);
            this.lbl_lst_plans.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_lst_plans.Name = "lbl_lst_plans";
            this.lbl_lst_plans.Size = new System.Drawing.Size(174, 17);
            this.lbl_lst_plans.TabIndex = 1;
            this.lbl_lst_plans.Text = "Voici la liste de vos plans :";
            // 
            // txt_recherche
            // 
            this.txt_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche.Location = new System.Drawing.Point(467, 0);
            this.txt_recherche.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche.Name = "txt_recherche";
            this.txt_recherche.Size = new System.Drawing.Size(203, 20);
            this.txt_recherche.TabIndex = 6;
            // 
            // lbl_recherche
            // 
            this.lbl_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_recherche.AutoSize = true;
            this.lbl_recherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_recherche.Location = new System.Drawing.Point(379, 4);
            this.lbl_recherche.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche.Name = "lbl_recherche";
            this.lbl_recherche.Size = new System.Drawing.Size(85, 17);
            this.lbl_recherche.TabIndex = 5;
            this.lbl_recherche.Text = "Recherche :";
            // 
            // btn_achat
            // 
            this.btn_achat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_achat.Location = new System.Drawing.Point(9, 331);
            this.btn_achat.Name = "btn_achat";
            this.btn_achat.Size = new System.Drawing.Size(162, 23);
            this.btn_achat.TabIndex = 7;
            this.btn_achat.Text = "Acheter un plan";
            this.btn_achat.UseVisualStyleBackColor = true;
            this.btn_achat.Click += new System.EventHandler(this.btn_achat_Click);
            // 
            // FrmPlan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(679, 366);
            this.Controls.Add(this.btn_achat);
            this.Controls.Add(this.txt_recherche);
            this.Controls.Add(this.lbl_recherche);
            this.Controls.Add(this.lbl_lst_plans);
            this.Controls.Add(this.dgv_plans);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmPlan";
            this.Text = "FrmPlan";
            this.Load += new System.EventHandler(this.FrmPlan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_plans)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_plans;
        private System.Windows.Forms.Label lbl_lst_plans;
        private System.Windows.Forms.TextBox txt_recherche;
        private System.Windows.Forms.Label lbl_recherche;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_debut;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fin;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_etat;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_type;
        private System.Windows.Forms.DataGridViewButtonColumn col_resilier;
        private System.Windows.Forms.Button btn_achat;
    }
}