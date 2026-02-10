namespace Architecture___HealthRun
{
    partial class FrmTarif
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTarif));
            this.lbl_description = new System.Windows.Forms.Label();
            this.btn_abo_menusel = new System.Windows.Forms.Button();
            this.lbl_abo_mensuel = new System.Windows.Forms.Label();
            this.lbl_abo_annuel = new System.Windows.Forms.Label();
            this.lbl_unitaire = new System.Windows.Forms.Label();
            this.btn_abo_annuel = new System.Windows.Forms.Button();
            this.btn_unitaire = new System.Windows.Forms.Button();
            this.lbl_precision = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_description
            // 
            this.lbl_description.AutoSize = true;
            this.lbl_description.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_description.Location = new System.Drawing.Point(44, 7);
            this.lbl_description.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_description.Name = "lbl_description";
            this.lbl_description.Size = new System.Drawing.Size(642, 153);
            this.lbl_description.TabIndex = 0;
            this.lbl_description.Text = resources.GetString("lbl_description.Text");
            // 
            // btn_abo_menusel
            // 
            this.btn_abo_menusel.Location = new System.Drawing.Point(74, 197);
            this.btn_abo_menusel.Margin = new System.Windows.Forms.Padding(2);
            this.btn_abo_menusel.Name = "btn_abo_menusel";
            this.btn_abo_menusel.Size = new System.Drawing.Size(134, 40);
            this.btn_abo_menusel.TabIndex = 4;
            this.btn_abo_menusel.Text = "Acheter";
            this.btn_abo_menusel.UseVisualStyleBackColor = true;
            this.btn_abo_menusel.Click += new System.EventHandler(this.btn_abo_menusel_Click);
            // 
            // lbl_abo_mensuel
            // 
            this.lbl_abo_mensuel.AutoSize = true;
            this.lbl_abo_mensuel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_abo_mensuel.Location = new System.Drawing.Point(44, 178);
            this.lbl_abo_mensuel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_abo_mensuel.Name = "lbl_abo_mensuel";
            this.lbl_abo_mensuel.Size = new System.Drawing.Size(198, 17);
            this.lbl_abo_mensuel.TabIndex = 7;
            this.lbl_abo_mensuel.Text = "11.90.- abonnement mensuel*";
            // 
            // lbl_abo_annuel
            // 
            this.lbl_abo_annuel.AutoSize = true;
            this.lbl_abo_annuel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_abo_annuel.Location = new System.Drawing.Point(44, 259);
            this.lbl_abo_annuel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_abo_annuel.Name = "lbl_abo_annuel";
            this.lbl_abo_annuel.Size = new System.Drawing.Size(196, 17);
            this.lbl_abo_annuel.TabIndex = 8;
            this.lbl_abo_annuel.Text = "109.90.- abonnement annuel*";
            this.lbl_abo_annuel.Click += new System.EventHandler(this.lbl_abo_annuel_Click);
            // 
            // lbl_unitaire
            // 
            this.lbl_unitaire.AutoSize = true;
            this.lbl_unitaire.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_unitaire.Location = new System.Drawing.Point(44, 338);
            this.lbl_unitaire.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_unitaire.Name = "lbl_unitaire";
            this.lbl_unitaire.Size = new System.Drawing.Size(230, 17);
            this.lbl_unitaire.TabIndex = 9;
            this.lbl_unitaire.Text = "9.90.- Achat de plan sportif unitaire";
            this.lbl_unitaire.Click += new System.EventHandler(this.lbl_unitaire_Click);
            // 
            // btn_abo_annuel
            // 
            this.btn_abo_annuel.Location = new System.Drawing.Point(74, 278);
            this.btn_abo_annuel.Margin = new System.Windows.Forms.Padding(2);
            this.btn_abo_annuel.Name = "btn_abo_annuel";
            this.btn_abo_annuel.Size = new System.Drawing.Size(134, 40);
            this.btn_abo_annuel.TabIndex = 10;
            this.btn_abo_annuel.Text = "Acheter";
            this.btn_abo_annuel.UseVisualStyleBackColor = true;
            this.btn_abo_annuel.Click += new System.EventHandler(this.btn_abo_annuel_Click);
            // 
            // btn_unitaire
            // 
            this.btn_unitaire.Location = new System.Drawing.Point(74, 357);
            this.btn_unitaire.Margin = new System.Windows.Forms.Padding(2);
            this.btn_unitaire.Name = "btn_unitaire";
            this.btn_unitaire.Size = new System.Drawing.Size(134, 40);
            this.btn_unitaire.TabIndex = 11;
            this.btn_unitaire.Text = "Acheter";
            this.btn_unitaire.UseVisualStyleBackColor = true;
            this.btn_unitaire.Click += new System.EventHandler(this.btn_unitaire_Click);
            // 
            // lbl_precision
            // 
            this.lbl_precision.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_precision.AutoSize = true;
            this.lbl_precision.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
            this.lbl_precision.Location = new System.Drawing.Point(44, 413);
            this.lbl_precision.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_precision.Name = "lbl_precision";
            this.lbl_precision.Size = new System.Drawing.Size(345, 13);
            this.lbl_precision.TabIndex = 12;
            this.lbl_precision.Text = "*Les abonnements vous permettent d\'avoir plusieurs plan sportif à la fois";
            // 
            // FrmTarif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(734, 436);
            this.Controls.Add(this.lbl_precision);
            this.Controls.Add(this.btn_unitaire);
            this.Controls.Add(this.btn_abo_annuel);
            this.Controls.Add(this.lbl_unitaire);
            this.Controls.Add(this.lbl_abo_annuel);
            this.Controls.Add(this.lbl_abo_mensuel);
            this.Controls.Add(this.btn_abo_menusel);
            this.Controls.Add(this.lbl_description);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FrmTarif";
            this.Text = "FrmTarif";
            this.Load += new System.EventHandler(this.FrmTarif_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_description;
        private System.Windows.Forms.Button btn_abo_menusel;
        private System.Windows.Forms.Label lbl_abo_mensuel;
        private System.Windows.Forms.Label lbl_abo_annuel;
        private System.Windows.Forms.Label lbl_unitaire;
        private System.Windows.Forms.Button btn_abo_annuel;
        private System.Windows.Forms.Button btn_unitaire;
        private System.Windows.Forms.Label lbl_precision;
    }
}