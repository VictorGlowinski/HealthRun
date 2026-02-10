namespace Architecture___HealthRun.Accueil
{
    partial class FrmAchatPlan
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_course = new System.Windows.Forms.Label();
            this.lbl_haut_corps = new System.Windows.Forms.Label();
            this.lbl_bas_corps = new System.Windows.Forms.Label();
            this.ckl_haut_corps = new System.Windows.Forms.CheckedListBox();
            this.ckl_bas_corps = new System.Windows.Forms.CheckedListBox();
            this.ckl_course = new System.Windows.Forms.CheckedListBox();
            this.btn_acheter = new System.Windows.Forms.Button();
            this.btn_annuler = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.label1.Location = new System.Drawing.Point(7, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(360, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Personnalisez votre plan sportif !";
            // 
            // lbl_course
            // 
            this.lbl_course.AutoSize = true;
            this.lbl_course.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_course.Location = new System.Drawing.Point(9, 38);
            this.lbl_course.Name = "lbl_course";
            this.lbl_course.Size = new System.Drawing.Size(53, 17);
            this.lbl_course.TabIndex = 1;
            this.lbl_course.Text = "Course";
            // 
            // lbl_haut_corps
            // 
            this.lbl_haut_corps.AutoSize = true;
            this.lbl_haut_corps.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_haut_corps.Location = new System.Drawing.Point(205, 38);
            this.lbl_haut_corps.Name = "lbl_haut_corps";
            this.lbl_haut_corps.Size = new System.Drawing.Size(207, 17);
            this.lbl_haut_corps.TabIndex = 2;
            this.lbl_haut_corps.Text = "Exercices pour le haut du corps";
            // 
            // lbl_bas_corps
            // 
            this.lbl_bas_corps.AutoSize = true;
            this.lbl_bas_corps.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_bas_corps.Location = new System.Drawing.Point(9, 165);
            this.lbl_bas_corps.Name = "lbl_bas_corps";
            this.lbl_bas_corps.Size = new System.Drawing.Size(202, 17);
            this.lbl_bas_corps.TabIndex = 3;
            this.lbl_bas_corps.Text = "Exercices pour le bas du corps";
            // 
            // ckl_haut_corps
            // 
            this.ckl_haut_corps.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ckl_haut_corps.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ckl_haut_corps.FormattingEnabled = true;
            this.ckl_haut_corps.Items.AddRange(new object[] {
            "Pompes",
            "Abdos",
            "Superman"});
            this.ckl_haut_corps.Location = new System.Drawing.Point(208, 58);
            this.ckl_haut_corps.Name = "ckl_haut_corps";
            this.ckl_haut_corps.Size = new System.Drawing.Size(168, 76);
            this.ckl_haut_corps.TabIndex = 6;
            // 
            // ckl_bas_corps
            // 
            this.ckl_bas_corps.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ckl_bas_corps.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ckl_bas_corps.FormattingEnabled = true;
            this.ckl_bas_corps.Items.AddRange(new object[] {
            "Fentes avant",
            "Fentes arrières",
            "Chaise"});
            this.ckl_bas_corps.Location = new System.Drawing.Point(12, 185);
            this.ckl_bas_corps.Name = "ckl_bas_corps";
            this.ckl_bas_corps.Size = new System.Drawing.Size(168, 76);
            this.ckl_bas_corps.TabIndex = 7;
            // 
            // ckl_course
            // 
            this.ckl_course.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ckl_course.FormattingEnabled = true;
            this.ckl_course.Items.AddRange(new object[] {
            "Course fractionnée",
            "Course à pied",
            "Course modérée"});
            this.ckl_course.Location = new System.Drawing.Point(12, 58);
            this.ckl_course.Name = "ckl_course";
            this.ckl_course.Size = new System.Drawing.Size(168, 76);
            this.ckl_course.TabIndex = 8;
            // 
            // btn_acheter
            // 
            this.btn_acheter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_acheter.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btn_acheter.Location = new System.Drawing.Point(12, 278);
            this.btn_acheter.Name = "btn_acheter";
            this.btn_acheter.Size = new System.Drawing.Size(168, 74);
            this.btn_acheter.TabIndex = 9;
            this.btn_acheter.Text = "Acheter";
            this.btn_acheter.UseVisualStyleBackColor = true;
            this.btn_acheter.Click += new System.EventHandler(this.btn_acheter_Click);
            // 
            // btn_annuler
            // 
            this.btn_annuler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_annuler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btn_annuler.Location = new System.Drawing.Point(186, 309);
            this.btn_annuler.Name = "btn_annuler";
            this.btn_annuler.Size = new System.Drawing.Size(108, 43);
            this.btn_annuler.TabIndex = 10;
            this.btn_annuler.Text = "Annuler";
            this.btn_annuler.UseVisualStyleBackColor = true;
            this.btn_annuler.Click += new System.EventHandler(this.btn_annuler_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmAchatPlan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 370);
            this.Controls.Add(this.btn_annuler);
            this.Controls.Add(this.btn_acheter);
            this.Controls.Add(this.ckl_course);
            this.Controls.Add(this.ckl_bas_corps);
            this.Controls.Add(this.ckl_haut_corps);
            this.Controls.Add(this.lbl_bas_corps);
            this.Controls.Add(this.lbl_haut_corps);
            this.Controls.Add(this.lbl_course);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(450, 409);
            this.Name = "FrmAchatPlan";
            this.Text = "FrmAchatPlan";
            this.Load += new System.EventHandler(this.FrmAchatPlan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_course;
        private System.Windows.Forms.Label lbl_haut_corps;
        private System.Windows.Forms.Label lbl_bas_corps;
        private System.Windows.Forms.CheckedListBox ckl_haut_corps;
        private System.Windows.Forms.CheckedListBox ckl_bas_corps;
        private System.Windows.Forms.CheckedListBox ckl_course;
        private System.Windows.Forms.Button btn_acheter;
        private System.Windows.Forms.Button btn_annuler;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}