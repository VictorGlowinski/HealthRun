namespace Architecture___HealthRun
{
    partial class FrmPaiement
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
            this.lbl_achats = new System.Windows.Forms.Label();
            this.dgv_paiements = new System.Windows.Forms.DataGridView();
            this.Dgv_txtbx_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_somme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_statut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_recherche_achat = new System.Windows.Forms.Label();
            this.txt_recherche = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_paiements)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_achats
            // 
            this.lbl_achats.AutoSize = true;
            this.lbl_achats.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_achats.Location = new System.Drawing.Point(9, 7);
            this.lbl_achats.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_achats.Name = "lbl_achats";
            this.lbl_achats.Size = new System.Drawing.Size(182, 17);
            this.lbl_achats.TabIndex = 0;
            this.lbl_achats.Text = "Voici la liste de vos achats :";
            // 
            // dgv_paiements
            // 
            this.dgv_paiements.AllowUserToAddRows = false;
            this.dgv_paiements.AllowUserToDeleteRows = false;
            this.dgv_paiements.AllowUserToResizeColumns = false;
            this.dgv_paiements.AllowUserToResizeRows = false;
            this.dgv_paiements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_paiements.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_paiements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_paiements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Dgv_txtbx_date,
            this.Dgv_txtbx_somme,
            this.Dgv_txtbx_statut});
            this.dgv_paiements.Location = new System.Drawing.Point(11, 25);
            this.dgv_paiements.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_paiements.Name = "dgv_paiements";
            this.dgv_paiements.ReadOnly = true;
            this.dgv_paiements.RowHeadersWidth = 51;
            this.dgv_paiements.RowTemplate.Height = 24;
            this.dgv_paiements.Size = new System.Drawing.Size(581, 331);
            this.dgv_paiements.TabIndex = 1;
            // 
            // Dgv_txtbx_date
            // 
            this.Dgv_txtbx_date.HeaderText = "Date";
            this.Dgv_txtbx_date.MinimumWidth = 6;
            this.Dgv_txtbx_date.Name = "Dgv_txtbx_date";
            this.Dgv_txtbx_date.ReadOnly = true;
            this.Dgv_txtbx_date.Width = 125;
            // 
            // Dgv_txtbx_somme
            // 
            this.Dgv_txtbx_somme.HeaderText = "Somme";
            this.Dgv_txtbx_somme.MinimumWidth = 6;
            this.Dgv_txtbx_somme.Name = "Dgv_txtbx_somme";
            this.Dgv_txtbx_somme.ReadOnly = true;
            this.Dgv_txtbx_somme.Width = 125;
            // 
            // Dgv_txtbx_statut
            // 
            this.Dgv_txtbx_statut.HeaderText = "Statut";
            this.Dgv_txtbx_statut.MinimumWidth = 6;
            this.Dgv_txtbx_statut.Name = "Dgv_txtbx_statut";
            this.Dgv_txtbx_statut.ReadOnly = true;
            this.Dgv_txtbx_statut.Width = 125;
            // 
            // lbl_recherche_achat
            // 
            this.lbl_recherche_achat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_recherche_achat.AutoSize = true;
            this.lbl_recherche_achat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_recherche_achat.Location = new System.Drawing.Point(274, 6);
            this.lbl_recherche_achat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche_achat.Name = "lbl_recherche_achat";
            this.lbl_recherche_achat.Size = new System.Drawing.Size(85, 17);
            this.lbl_recherche_achat.TabIndex = 2;
            this.lbl_recherche_achat.Text = "Recherche :";
            // 
            // txt_recherche
            // 
            this.txt_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche.Location = new System.Drawing.Point(363, 2);
            this.txt_recherche.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche.Name = "txt_recherche";
            this.txt_recherche.Size = new System.Drawing.Size(230, 20);
            this.txt_recherche.TabIndex = 3;
            // 
            // FrmPaiement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(601, 366);
            this.Controls.Add(this.txt_recherche);
            this.Controls.Add(this.lbl_recherche_achat);
            this.Controls.Add(this.dgv_paiements);
            this.Controls.Add(this.lbl_achats);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmPaiement";
            this.Text = "FrmPaiement";
            this.Load += new System.EventHandler(this.FrmPaiement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_paiements)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_achats;
        private System.Windows.Forms.DataGridView dgv_paiements;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_somme;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_statut;
        private System.Windows.Forms.Label lbl_recherche_achat;
        private System.Windows.Forms.TextBox txt_recherche;
    }
}