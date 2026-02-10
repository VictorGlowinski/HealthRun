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
    public partial class FrmCommentaire : Form
    {
        public FrmCommentaire()
        {
            InitializeComponent();
        }

        private void dgv_commentaire_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Si on clique sur un commentaire, on affiche l'exercice correspondant
            FrmExercice exercice = new FrmExercice();
            exercice.MdiParent = this.MdiParent;
            exercice.WindowState = FormWindowState.Maximized;
            exercice.Show();
        }
        

        private void btn_commentaire_Click(object sender, EventArgs e)
        {
            //Si on souhaite ajouter un commentaire, il faut dabord savoir quel exercice on commente
            FrmExercice exercice = new FrmExercice();
            exercice.MdiParent = this.MdiParent;
            exercice.WindowState = FormWindowState.Maximized;
            exercice.Show();
            exercice.ShowMessage();

        }

        private void FrmCommentaire_Load(object sender, EventArgs e)
        {
            //lors du chargement de la page, on change la couleur des boutons et on ajoute des données
            changeButtonColor();
            addData();
        }

        private void changeButtonColor()
        {
            // méthode permettant de changer la couleur des boutons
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

        private void addData()
        {
            // méthode permettant d'ajouter des données brutes dans le tableau
            dgv_commentaire.Rows.Add("Très bon exercice", "Course à pied 30 minutes");
        }
    }
}
