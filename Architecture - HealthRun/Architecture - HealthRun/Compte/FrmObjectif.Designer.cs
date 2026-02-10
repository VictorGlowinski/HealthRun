namespace Architecture___HealthRun
{
    partial class FrmObjectif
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
            this.btn_ajout_objectif = new System.Windows.Forms.Button();
            this.lbl_lst_objectif = new System.Windows.Forms.Label();
            this.dgv_listeObjectifs = new System.Windows.Forms.DataGridView();
            this.Dgv_txtbx_description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_debut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_fin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_statut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_recherche = new System.Windows.Forms.Label();
            this.txt_recherche = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_listeObjectifs)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_ajout_objectif
            // 
            this.btn_ajout_objectif.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_ajout_objectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_ajout_objectif.Location = new System.Drawing.Point(9, 224);
            this.btn_ajout_objectif.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ajout_objectif.Name = "btn_ajout_objectif";
            this.btn_ajout_objectif.Size = new System.Drawing.Size(134, 43);
            this.btn_ajout_objectif.TabIndex = 0;
            this.btn_ajout_objectif.Text = "Ajouter un objectif";
            this.btn_ajout_objectif.UseVisualStyleBackColor = true;
            this.btn_ajout_objectif.Click += new System.EventHandler(this.btn_ajout_objectif_Click);
            // 
            // lbl_lst_objectif
            // 
            this.lbl_lst_objectif.AutoSize = true;
            this.lbl_lst_objectif.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_lst_objectif.Location = new System.Drawing.Point(6, 5);
            this.lbl_lst_objectif.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_lst_objectif.Name = "lbl_lst_objectif";
            this.lbl_lst_objectif.Size = new System.Drawing.Size(192, 17);
            this.lbl_lst_objectif.TabIndex = 1;
            this.lbl_lst_objectif.Text = "Voici la liste de vos objectifs :";
            // 
            // dgv_listeObjectifs
            // 
            this.dgv_listeObjectifs.AllowUserToAddRows = false;
            this.dgv_listeObjectifs.AllowUserToDeleteRows = false;
            this.dgv_listeObjectifs.AllowUserToResizeColumns = false;
            this.dgv_listeObjectifs.AllowUserToResizeRows = false;
            this.dgv_listeObjectifs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_listeObjectifs.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_listeObjectifs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_listeObjectifs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Dgv_txtbx_description,
            this.Dgv_txtbx_debut,
            this.Dgv_txtbx_fin,
            this.Dgv_txtbx_statut});
            this.dgv_listeObjectifs.Location = new System.Drawing.Point(9, 26);
            this.dgv_listeObjectifs.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_listeObjectifs.Name = "dgv_listeObjectifs";
            this.dgv_listeObjectifs.ReadOnly = true;
            this.dgv_listeObjectifs.RowHeadersWidth = 51;
            this.dgv_listeObjectifs.RowTemplate.Height = 24;
            this.dgv_listeObjectifs.Size = new System.Drawing.Size(557, 194);
            this.dgv_listeObjectifs.TabIndex = 2;
            // 
            // Dgv_txtbx_description
            // 
            this.Dgv_txtbx_description.HeaderText = "Description";
            this.Dgv_txtbx_description.MinimumWidth = 6;
            this.Dgv_txtbx_description.Name = "Dgv_txtbx_description";
            this.Dgv_txtbx_description.ReadOnly = true;
            this.Dgv_txtbx_description.Width = 125;
            // 
            // Dgv_txtbx_debut
            // 
            this.Dgv_txtbx_debut.HeaderText = "Date de début";
            this.Dgv_txtbx_debut.MinimumWidth = 6;
            this.Dgv_txtbx_debut.Name = "Dgv_txtbx_debut";
            this.Dgv_txtbx_debut.ReadOnly = true;
            this.Dgv_txtbx_debut.Width = 125;
            // 
            // Dgv_txtbx_fin
            // 
            this.Dgv_txtbx_fin.HeaderText = "Date de fin";
            this.Dgv_txtbx_fin.MinimumWidth = 6;
            this.Dgv_txtbx_fin.Name = "Dgv_txtbx_fin";
            this.Dgv_txtbx_fin.ReadOnly = true;
            this.Dgv_txtbx_fin.Width = 125;
            // 
            // Dgv_txtbx_statut
            // 
            this.Dgv_txtbx_statut.HeaderText = "Satut";
            this.Dgv_txtbx_statut.MinimumWidth = 6;
            this.Dgv_txtbx_statut.Name = "Dgv_txtbx_statut";
            this.Dgv_txtbx_statut.ReadOnly = true;
            this.Dgv_txtbx_statut.Width = 125;
            // 
            // lbl_recherche
            // 
            this.lbl_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_recherche.AutoSize = true;
            this.lbl_recherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_recherche.Location = new System.Drawing.Point(303, 5);
            this.lbl_recherche.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche.Name = "lbl_recherche";
            this.lbl_recherche.Size = new System.Drawing.Size(85, 17);
            this.lbl_recherche.TabIndex = 3;
            this.lbl_recherche.Text = "Recherche :";
            // 
            // txt_recherche
            // 
            this.txt_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche.Location = new System.Drawing.Point(392, 2);
            this.txt_recherche.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche.Name = "txt_recherche";
            this.txt_recherche.Size = new System.Drawing.Size(175, 20);
            this.txt_recherche.TabIndex = 4;
            // 
            // FrmObjectif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(575, 269);
            this.Controls.Add(this.txt_recherche);
            this.Controls.Add(this.lbl_recherche);
            this.Controls.Add(this.dgv_listeObjectifs);
            this.Controls.Add(this.lbl_lst_objectif);
            this.Controls.Add(this.btn_ajout_objectif);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(371, 127);
            this.Name = "FrmObjectif";
            this.Text = "FrmObjectif";
            this.Load += new System.EventHandler(this.FrmObjectif_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_listeObjectifs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_ajout_objectif;
        private System.Windows.Forms.Label lbl_lst_objectif;
        private System.Windows.Forms.DataGridView dgv_listeObjectifs;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_debut;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_fin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_statut;
        private System.Windows.Forms.Label lbl_recherche;
        private System.Windows.Forms.TextBox txt_recherche;
    }
}