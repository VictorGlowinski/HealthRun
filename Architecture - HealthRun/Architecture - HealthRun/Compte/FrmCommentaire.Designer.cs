namespace Architecture___HealthRun
{
    partial class FrmCommentaire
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
            this.btn_commentaire = new System.Windows.Forms.Button();
            this.dgv_commentaire = new System.Windows.Forms.DataGridView();
            this.col_difficulté = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_exerciceid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_commentaire = new System.Windows.Forms.Label();
            this.txt_recherche_commentaire = new System.Windows.Forms.TextBox();
            this.lbl_recherche_commentaire = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_commentaire)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_commentaire
            // 
            this.btn_commentaire.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_commentaire.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_commentaire.Location = new System.Drawing.Point(9, 314);
            this.btn_commentaire.Margin = new System.Windows.Forms.Padding(2);
            this.btn_commentaire.Name = "btn_commentaire";
            this.btn_commentaire.Size = new System.Drawing.Size(189, 41);
            this.btn_commentaire.TabIndex = 0;
            this.btn_commentaire.Text = "Ajouter un commentaire";
            this.btn_commentaire.UseVisualStyleBackColor = true;
            this.btn_commentaire.Click += new System.EventHandler(this.btn_commentaire_Click);
            // 
            // dgv_commentaire
            // 
            this.dgv_commentaire.AllowUserToAddRows = false;
            this.dgv_commentaire.AllowUserToDeleteRows = false;
            this.dgv_commentaire.AllowUserToResizeColumns = false;
            this.dgv_commentaire.AllowUserToResizeRows = false;
            this.dgv_commentaire.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_commentaire.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_commentaire.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_commentaire.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_difficulté,
            this.col_exerciceid});
            this.dgv_commentaire.Location = new System.Drawing.Point(9, 25);
            this.dgv_commentaire.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_commentaire.Name = "dgv_commentaire";
            this.dgv_commentaire.ReadOnly = true;
            this.dgv_commentaire.RowHeadersWidth = 51;
            this.dgv_commentaire.RowTemplate.Height = 24;
            this.dgv_commentaire.Size = new System.Drawing.Size(578, 284);
            this.dgv_commentaire.TabIndex = 1;
            this.dgv_commentaire.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_commentaire_CellContentClick);
            // 
            // col_difficulté
            // 
            this.col_difficulté.HeaderText = "Difficulté";
            this.col_difficulté.MinimumWidth = 6;
            this.col_difficulté.Name = "col_difficulté";
            this.col_difficulté.ReadOnly = true;
            this.col_difficulté.Width = 125;
            // 
            // col_exerciceid
            // 
            this.col_exerciceid.FillWeight = 400F;
            this.col_exerciceid.HeaderText = "Exercice";
            this.col_exerciceid.MinimumWidth = 6;
            this.col_exerciceid.Name = "col_exerciceid";
            this.col_exerciceid.ReadOnly = true;
            this.col_exerciceid.Width = 400;
            // 
            // lbl_commentaire
            // 
            this.lbl_commentaire.AutoSize = true;
            this.lbl_commentaire.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_commentaire.Location = new System.Drawing.Point(6, 6);
            this.lbl_commentaire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_commentaire.Name = "lbl_commentaire";
            this.lbl_commentaire.Size = new System.Drawing.Size(216, 16);
            this.lbl_commentaire.TabIndex = 2;
            this.lbl_commentaire.Text = "Voici la liste de vos commentaires :";
            // 
            // txt_recherche_commentaire
            // 
            this.txt_recherche_commentaire.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche_commentaire.Location = new System.Drawing.Point(401, 2);
            this.txt_recherche_commentaire.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche_commentaire.Name = "txt_recherche_commentaire";
            this.txt_recherche_commentaire.Size = new System.Drawing.Size(186, 20);
            this.txt_recherche_commentaire.TabIndex = 6;
            // 
            // lbl_recherche_commentaire
            // 
            this.lbl_recherche_commentaire.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_recherche_commentaire.AutoSize = true;
            this.lbl_recherche_commentaire.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_recherche_commentaire.Location = new System.Drawing.Point(319, 6);
            this.lbl_recherche_commentaire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche_commentaire.Name = "lbl_recherche_commentaire";
            this.lbl_recherche_commentaire.Size = new System.Drawing.Size(79, 16);
            this.lbl_recherche_commentaire.TabIndex = 5;
            this.lbl_recherche_commentaire.Text = "Recherche :";
            // 
            // FrmCommentaire
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 366);
            this.Controls.Add(this.txt_recherche_commentaire);
            this.Controls.Add(this.lbl_recherche_commentaire);
            this.Controls.Add(this.lbl_commentaire);
            this.Controls.Add(this.dgv_commentaire);
            this.Controls.Add(this.btn_commentaire);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmCommentaire";
            this.Text = "FrmCommentaire";
            this.Load += new System.EventHandler(this.FrmCommentaire_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_commentaire)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_commentaire;
        private System.Windows.Forms.DataGridView dgv_commentaire;
        private System.Windows.Forms.Label lbl_commentaire;
        private System.Windows.Forms.TextBox txt_recherche_commentaire;
        private System.Windows.Forms.Label lbl_recherche_commentaire;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_difficulté;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_exerciceid;
    }
}