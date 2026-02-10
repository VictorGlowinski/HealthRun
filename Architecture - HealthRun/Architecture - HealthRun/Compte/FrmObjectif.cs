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
    public partial class FrmObjectif : Form
    {
        public FrmObjectif()
        {
            InitializeComponent();
        }

        

        private void btn_ajout_objectif_Click(object sender, EventArgs e)
        {
            //aller à la page d'ajout d'objectif
            FrmAjoutObjectif ajoutObjectif = new FrmAjoutObjectif();
            ajoutObjectif.Show();
        }

        //ajouter un objectif à la liste des objectifs
        public void ajouterObjectif(String description, DateTime date_debut, DateTime date_fin, String statut)
        {
            //ajout de l'objectif dans le tableau
            dgv_listeObjectifs.Rows.Add(description, date_debut.ToString(), date_fin.ToString(), statut);
            dgv_listeObjectifs.Refresh();
        }
        
        // méthode permettant d'appeler la méthode qui change couleur des boutons au chargement de la page
        private void FrmObjectif_Load(object sender, EventArgs e)
        {
            changeButtonColor();
        }

        // méthode permettant de changer la couleur des boutons
        private void changeButtonColor()
        {
            // parcours de tous les contrôles de la page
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
    }
}
