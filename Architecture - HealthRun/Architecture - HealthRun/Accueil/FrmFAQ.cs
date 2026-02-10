using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Architecture___HealthRun
{
    public partial class FrmFAQ : Form
    {
        public FrmFAQ()
        {
            InitializeComponent();
            this.KeyPreview = true; //on active la prise en compte des touches du clavier
            this.KeyDown += new KeyEventHandler(FrmFAQ_KeyDown);//on associe la méthode FrmFAQ_KeyDown à l'événement KeyDown
        }

        

        private void dgv_faq_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_question_Click(object sender, EventArgs e)
        {
            //ajout d'une question
            if (txt_question.Text == "")
            {
                //si la question est vide on affiche un message d'erreur
                MessageBox.Show("Veuillez saisir une question", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                dgv_faq.Rows.Add(txt_question.Text, "En attente...");
            }
        }

        private void changeButtonColor()
        {
            // personalisation des boutons
            // on parcourt les contrôles de la page
            // si le contrôle est un bouton on change sa couleur de fond en jaune et sa couleur de texte en noir
            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    Button b = (Button)c;
                    b.BackColor = Color.Yellow;
                    b.ForeColor = Color.Black;
                }
            }
        }

        private void FrmFAQ_Load(object sender, EventArgs e)
        {

        }
        private void FrmFAQ_KeyDown(object sender, KeyEventArgs e)
        {
            //si l'utilisateur appuie sur la touche entrée, on simule un clic sur le bouton question
            if (e.KeyCode == Keys.Enter)
            {
                btn_question.PerformClick();
            }
        }
    }
}
