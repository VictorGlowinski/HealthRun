namespace Architecture___HealthRun
{
    partial class FrmFAQ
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
            this.dgv_faq = new System.Windows.Forms.DataGridView();
            this.col_question = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_reponse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_question = new System.Windows.Forms.Button();
            this.lbl_recherche_question = new System.Windows.Forms.Label();
            this.txt_recherche_question = new System.Windows.Forms.TextBox();
            this.txt_question = new System.Windows.Forms.TextBox();
            this.lbl_poser_question = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_faq)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_faq
            // 
            this.dgv_faq.AllowUserToAddRows = false;
            this.dgv_faq.AllowUserToDeleteRows = false;
            this.dgv_faq.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_faq.BackgroundColor = System.Drawing.Color.Orange;
            this.dgv_faq.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_faq.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_question,
            this.col_reponse});
            this.dgv_faq.Location = new System.Drawing.Point(9, 35);
            this.dgv_faq.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_faq.Name = "dgv_faq";
            this.dgv_faq.ReadOnly = true;
            this.dgv_faq.RowHeadersWidth = 51;
            this.dgv_faq.RowTemplate.Height = 24;
            this.dgv_faq.Size = new System.Drawing.Size(531, 202);
            this.dgv_faq.TabIndex = 0;
            this.dgv_faq.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_faq_CellContentClick);
            // 
            // col_question
            // 
            this.col_question.HeaderText = "Question";
            this.col_question.MinimumWidth = 6;
            this.col_question.Name = "col_question";
            this.col_question.ReadOnly = true;
            this.col_question.Width = 125;
            // 
            // col_reponse
            // 
            this.col_reponse.HeaderText = "Réponse";
            this.col_reponse.MinimumWidth = 6;
            this.col_reponse.Name = "col_reponse";
            this.col_reponse.ReadOnly = true;
            this.col_reponse.Width = 125;
            // 
            // btn_question
            // 
            this.btn_question.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_question.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_question.Location = new System.Drawing.Point(9, 326);
            this.btn_question.Margin = new System.Windows.Forms.Padding(2);
            this.btn_question.Name = "btn_question";
            this.btn_question.Size = new System.Drawing.Size(162, 36);
            this.btn_question.TabIndex = 1;
            this.btn_question.Text = "Poser une question";
            this.btn_question.UseVisualStyleBackColor = true;
            this.btn_question.Click += new System.EventHandler(this.btn_question_Click);
            // 
            // lbl_recherche_question
            // 
            this.lbl_recherche_question.AutoSize = true;
            this.lbl_recherche_question.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_recherche_question.Location = new System.Drawing.Point(9, 9);
            this.lbl_recherche_question.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recherche_question.Name = "lbl_recherche_question";
            this.lbl_recherche_question.Size = new System.Drawing.Size(176, 17);
            this.lbl_recherche_question.TabIndex = 2;
            this.lbl_recherche_question.Text = "Rechercher une question :";
            // 
            // txt_recherche_question
            // 
            this.txt_recherche_question.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_recherche_question.Location = new System.Drawing.Point(189, 6);
            this.txt_recherche_question.Margin = new System.Windows.Forms.Padding(2);
            this.txt_recherche_question.Name = "txt_recherche_question";
            this.txt_recherche_question.Size = new System.Drawing.Size(351, 20);
            this.txt_recherche_question.TabIndex = 3;
            // 
            // txt_question
            // 
            this.txt_question.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_question.Location = new System.Drawing.Point(9, 258);
            this.txt_question.Margin = new System.Windows.Forms.Padding(2);
            this.txt_question.Multiline = true;
            this.txt_question.Name = "txt_question";
            this.txt_question.Size = new System.Drawing.Size(531, 64);
            this.txt_question.TabIndex = 4;
            // 
            // lbl_poser_question
            // 
            this.lbl_poser_question.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_poser_question.AutoSize = true;
            this.lbl_poser_question.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_poser_question.Location = new System.Drawing.Point(6, 239);
            this.lbl_poser_question.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_poser_question.Name = "lbl_poser_question";
            this.lbl_poser_question.Size = new System.Drawing.Size(165, 17);
            this.lbl_poser_question.TabIndex = 5;
            this.lbl_poser_question.Text = "Posez votre question ici !";
            // 
            // FrmFAQ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(566, 404);
            this.Controls.Add(this.lbl_poser_question);
            this.Controls.Add(this.txt_question);
            this.Controls.Add(this.txt_recherche_question);
            this.Controls.Add(this.lbl_recherche_question);
            this.Controls.Add(this.btn_question);
            this.Controls.Add(this.dgv_faq);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(582, 379);
            this.Name = "FrmFAQ";
            this.Text = "FrmFAQ";
            this.Load += new System.EventHandler(this.FrmFAQ_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_faq)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_faq;
        private System.Windows.Forms.Button btn_question;
        private System.Windows.Forms.Label lbl_recherche_question;
        private System.Windows.Forms.TextBox txt_recherche_question;
        private System.Windows.Forms.TextBox txt_question;
        private System.Windows.Forms.Label lbl_poser_question;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_question;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_reponse;
    }
}