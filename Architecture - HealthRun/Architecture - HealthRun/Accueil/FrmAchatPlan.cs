using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Architecture___HealthRun.Accueil
{
    public partial class FrmAchatPlan : Form
    {
        public FrmAchatPlan()
        {
            InitializeComponent();  
            this.KeyPreview = true; // Active la prévisualisation des touches pour que le formulaire puisse intercepter les événements clavier avant les contrôles
            this.KeyDown += new KeyEventHandler(FrmAchatPlan_KeyDown); // Ajoute un gestionnaire d'événement pour KeyDown
        }

        // Gestionnaire d'événements pour le bouton 'acheter'
        private void btn_acheter_Click(object sender, EventArgs e)
        {
            // Vérifie si au moins un élément est sélectionné dans chaque liste (course, haut du corps, bas du corps)
            if (ckl_course.CheckedItems.Count == 0 || ckl_haut_corps.CheckedItems.Count == 0 || ckl_bas_corps.CheckedItems.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner au moins un exercice pour chaque catégorie", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Votre plan sportif a bien été enregistré", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Ferme le formulaire
            }
        }

        // Gestionnaire d'événements pour le bouton 'annuler'
        private void btn_annuler_Click(object sender, EventArgs e)
        {
            this.Close(); // Ferme le formulaire
        }

        // Gestionnaire d'événements pour le chargement du formulaire
        private void FrmAchatPlan_Load(object sender, EventArgs e)
        {
            changeButtonColor(); // Change la couleur des boutons lors du chargement
        }

        // Méthode pour changer la couleur des boutons
        private void changeButtonColor()
        {
            foreach (Control c in this.Controls) // Parcourt tous les contrôles dans le formulaire
            {
                if (c is Button) // Si le contrôle est un bouton
                {
                    Button b = (Button)c;
                    b.BackColor = Color.Yellow; // Définit la couleur de fond à jaune
                    b.ForeColor = Color.Black;  // Définit la couleur du texte à noir
                }
            }
        }

        // Gestionnaire d'événements pour les touches du clavier
        public void FrmAchatPlan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Si la touche 'Entrée' est pressée
            {
                btn_acheter_Click(this, new EventArgs()); // Simule un clic sur le bouton acheter
            }
            else if (e.KeyCode == Keys.Escape) // Si la touche 'Échap' est pressée
            {
                btn_annuler_Click(this, new EventArgs()); // Simule un clic sur le bouton annuler
            }
        }
    }
}
