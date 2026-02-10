namespace Architecture___HealthRun
{
    partial class FrmProgression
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
            this.txt_recherche = new System.Windows.Forms.TextBox();
            this.lbl_recherche = new System.Windows.Forms.Label();
            this.lbl_progression = new System.Windows.Forms.Label();
            this.dgv_progression = new System.Windows.Forms.DataGridView();
            this.Dgv_txtbx_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_distance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_calories = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Dgv_txtbx_temps = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_ajout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_progression)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_recherche
            // 
            this.txt_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche.Location = new System.Drawing.Point(509, 4);
            this.txt_recherche.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche.Name = "txt_recherche";
            this.txt_recherche.Size = new System.Drawing.Size(170, 20);
            this.txt_recherche.TabIndex = 14;
            // 
            // lbl_recherche
            // 
            this.lbl_recherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_recherche.AutoSize = true;
            this.lbl_recherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_recherche.Location = new System.Drawing.Point(421, 7);
            this.lbl_recherche.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche.Name = "lbl_recherche";
            this.lbl_recherche.Size = new System.Drawing.Size(85, 17);
            this.lbl_recherche.TabIndex = 13;
            this.lbl_recherche.Text = "Recherche :";
            // 
            // lbl_progression
            // 
            this.lbl_progression.AutoSize = true;
            this.lbl_progression.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_progression.Location = new System.Drawing.Point(7, 7);
            this.lbl_progression.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_progression.Name = "lbl_progression";
            this.lbl_progression.Size = new System.Drawing.Size(265, 17);
            this.lbl_progression.TabIndex = 12;
            this.lbl_progression.Text = "Voici votre progression de chaque mois :";
            // 
            // dgv_progression
            // 
            this.dgv_progression.AllowUserToAddRows = false;
            this.dgv_progression.AllowUserToDeleteRows = false;
            this.dgv_progression.AllowUserToResizeColumns = false;
            this.dgv_progression.AllowUserToResizeRows = false;
            this.dgv_progression.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_progression.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_progression.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_progression.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Dgv_txtbx_date,
            this.Dgv_txtbx_distance,
            this.Dgv_txtbx_calories,
            this.Dgv_txtbx_temps});
            this.dgv_progression.Location = new System.Drawing.Point(9, 25);
            this.dgv_progression.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_progression.Name = "dgv_progression";
            this.dgv_progression.ReadOnly = true;
            this.dgv_progression.RowHeadersWidth = 51;
            this.dgv_progression.RowTemplate.Height = 24;
            this.dgv_progression.Size = new System.Drawing.Size(670, 208);
            this.dgv_progression.TabIndex = 11;
            // 
            // Dgv_txtbx_date
            // 
            this.Dgv_txtbx_date.HeaderText = "Date";
            this.Dgv_txtbx_date.MinimumWidth = 6;
            this.Dgv_txtbx_date.Name = "Dgv_txtbx_date";
            this.Dgv_txtbx_date.ReadOnly = true;
            this.Dgv_txtbx_date.Width = 125;
            // 
            // Dgv_txtbx_distance
            // 
            this.Dgv_txtbx_distance.HeaderText = "Distance parcourus";
            this.Dgv_txtbx_distance.MinimumWidth = 6;
            this.Dgv_txtbx_distance.Name = "Dgv_txtbx_distance";
            this.Dgv_txtbx_distance.ReadOnly = true;
            this.Dgv_txtbx_distance.Width = 125;
            // 
            // Dgv_txtbx_calories
            // 
            this.Dgv_txtbx_calories.HeaderText = "Calories perdus";
            this.Dgv_txtbx_calories.MinimumWidth = 6;
            this.Dgv_txtbx_calories.Name = "Dgv_txtbx_calories";
            this.Dgv_txtbx_calories.ReadOnly = true;
            this.Dgv_txtbx_calories.Width = 125;
            // 
            // Dgv_txtbx_temps
            // 
            this.Dgv_txtbx_temps.HeaderText = "Temps total de course";
            this.Dgv_txtbx_temps.MinimumWidth = 6;
            this.Dgv_txtbx_temps.Name = "Dgv_txtbx_temps";
            this.Dgv_txtbx_temps.ReadOnly = true;
            this.Dgv_txtbx_temps.Width = 125;
            // 
            // btn_ajout
            // 
            this.btn_ajout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_ajout.Location = new System.Drawing.Point(9, 238);
            this.btn_ajout.Name = "btn_ajout";
            this.btn_ajout.Size = new System.Drawing.Size(170, 34);
            this.btn_ajout.TabIndex = 15;
            this.btn_ajout.Text = "Simulation d\'un ajout";
            this.btn_ajout.UseVisualStyleBackColor = true;
            this.btn_ajout.Click += new System.EventHandler(this.btn_ajout_Click);
            // 
            // FrmProgression
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 284);
            this.Controls.Add(this.btn_ajout);
            this.Controls.Add(this.txt_recherche);
            this.Controls.Add(this.lbl_recherche);
            this.Controls.Add(this.lbl_progression);
            this.Controls.Add(this.dgv_progression);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmProgression";
            this.Text = "FrmProgression";
            this.Load += new System.EventHandler(this.FrmProgression_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_progression)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_recherche;
        private System.Windows.Forms.Label lbl_recherche;
        private System.Windows.Forms.Label lbl_progression;
        private System.Windows.Forms.DataGridView dgv_progression;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_distance;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_calories;
        private System.Windows.Forms.DataGridViewTextBoxColumn Dgv_txtbx_temps;
        private System.Windows.Forms.Button btn_ajout;
    }
}