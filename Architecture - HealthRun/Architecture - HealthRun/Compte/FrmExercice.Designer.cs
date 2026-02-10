namespace Architecture___HealthRun
{
    partial class FrmExercice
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
            this.dgv_exercice = new System.Windows.Forms.DataGridView();
            this.col_intensite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_duree = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_afficherMessage = new System.Windows.Forms.Label();
            this.lbl_exercice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_exercice)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_exercice
            // 
            this.dgv_exercice.AllowUserToAddRows = false;
            this.dgv_exercice.AllowUserToDeleteRows = false;
            this.dgv_exercice.AllowUserToResizeColumns = false;
            this.dgv_exercice.AllowUserToResizeRows = false;
            this.dgv_exercice.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_exercice.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_exercice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_exercice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_intensite,
            this.col_date,
            this.col_description,
            this.col_duree});
            this.dgv_exercice.Location = new System.Drawing.Point(12, 28);
            this.dgv_exercice.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_exercice.Name = "dgv_exercice";
            this.dgv_exercice.ReadOnly = true;
            this.dgv_exercice.RowHeadersWidth = 51;
            this.dgv_exercice.RowTemplate.Height = 24;
            this.dgv_exercice.Size = new System.Drawing.Size(629, 356);
            this.dgv_exercice.TabIndex = 0;
            this.dgv_exercice.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_exercice_CellContentClick);
            // 
            // col_intensite
            // 
            this.col_intensite.HeaderText = "Intensite";
            this.col_intensite.MinimumWidth = 6;
            this.col_intensite.Name = "col_intensite";
            this.col_intensite.ReadOnly = true;
            this.col_intensite.Width = 125;
            // 
            // col_date
            // 
            this.col_date.HeaderText = "Date";
            this.col_date.MinimumWidth = 6;
            this.col_date.Name = "col_date";
            this.col_date.ReadOnly = true;
            this.col_date.Width = 125;
            // 
            // col_description
            // 
            this.col_description.HeaderText = "Description";
            this.col_description.MinimumWidth = 6;
            this.col_description.Name = "col_description";
            this.col_description.ReadOnly = true;
            this.col_description.Width = 125;
            // 
            // col_duree
            // 
            this.col_duree.HeaderText = "Durée";
            this.col_duree.MinimumWidth = 6;
            this.col_duree.Name = "col_duree";
            this.col_duree.ReadOnly = true;
            this.col_duree.Width = 125;
            // 
            // lbl_afficherMessage
            // 
            this.lbl_afficherMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_afficherMessage.AutoSize = true;
            this.lbl_afficherMessage.Location = new System.Drawing.Point(12, 386);
            this.lbl_afficherMessage.Name = "lbl_afficherMessage";
            this.lbl_afficherMessage.Size = new System.Drawing.Size(31, 16);
            this.lbl_afficherMessage.TabIndex = 2;
            this.lbl_afficherMessage.Text = "ddd";
            this.lbl_afficherMessage.Click += new System.EventHandler(this.lbl_afficherMessage_Click);
            // 
            // lbl_exercice
            // 
            this.lbl_exercice.AutoSize = true;
            this.lbl_exercice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_exercice.Location = new System.Drawing.Point(12, 9);
            this.lbl_exercice.Name = "lbl_exercice";
            this.lbl_exercice.Size = new System.Drawing.Size(199, 17);
            this.lbl_exercice.TabIndex = 3;
            this.lbl_exercice.Text = "Voici la liste de vos exercices :";
            // 
            // FrmExercice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(653, 411);
            this.Controls.Add(this.lbl_exercice);
            this.Controls.Add(this.lbl_afficherMessage);
            this.Controls.Add(this.dgv_exercice);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmExercice";
            this.Text = "FrmExercice";
            this.Load += new System.EventHandler(this.FrmExercice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_exercice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_exercice;
        private System.Windows.Forms.Label lbl_afficherMessage;
        private System.Windows.Forms.Label lbl_exercice;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_intensite;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_description;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_duree;
    }
}