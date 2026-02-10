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
    public partial class FrmAjoutComm : Form
    {
        public FrmAjoutComm()
        {
            InitializeComponent();
        }

        private void FrmAjoutComm_Load(object sender, EventArgs e)
        {
            //appel d'une méthode qui permet de changer la couleur des boutons
            changeButtonColor();
        }

        private void btn_annuler_Click(object sender, EventArgs e)
        {
            //Si on annule le commentaire on retourne à la page d'exercice
            FrmExercice exercice = new FrmExercice();
            exercice.MdiParent = this.MdiParent;
            exercice.WindowState = FormWindowState.Maximized;
            exercice.Show();
        }

        private void changeButtonColor()
        {
            // personalisation des boutons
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

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            //Si on ajoute un commentaire on retourne à la page de commentaire
            FrmCommentaire commentaire = new FrmCommentaire();
            commentaire.MdiParent = this.MdiParent;
            commentaire.WindowState = FormWindowState.Maximized;
            commentaire.Show();
        }

        
    }
}
