using Architecture___HealthRun.Accueil;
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
    public partial class FrmPlan : Form
    {
        public FrmPlan()
        {
            InitializeComponent();
        }

        // Méthode pour ajouter des données initiales au DataGridView
        private void addData()
        {
            // Ajout de deux lignes au DataGridView avec des données prédéfinies
            dgv_plans.Rows.Add("Plan 1", "10.03.2024", "10.04.2024", "Terminé", "Unitaire", "N/A");
            dgv_plans.Rows.Add("Plan 2", "10.03.2024", "10.04.2024", "En cours", "Abonnement", "Résilier");

            // Mise à jour de la visibilité et de la possibilité d'interaction avec les boutons
            updateButtonVisibility();
        }

        // Méthode pour mettre à jour la visibilité et la possibilité d'interaction avec les boutons dans le DataGridView
        private void updateButtonVisibility()
        {
            // Parcours de chaque ligne dans le DataGridView
            foreach (DataGridViewRow row in dgv_plans.Rows)
            {
                // Condition pour définir la valeur et l'accessibilité du bouton en fonction du type de plan
                if (row.Cells[4].Value.ToString() == "Unitaire")
                {
                    row.Cells[5].Value = "N/A";       // Définit le bouton comme "N/A"
                    row.Cells[5].ReadOnly = true;     // Rend le bouton non cliquable
                }
                else
                {
                    row.Cells[5].Value = "Résilier";   // Définit le bouton comme "Résilier"
                    row.Cells[5].ReadOnly = false;    // Rend le bouton cliquable
                }
            }
        }

        // Méthode appelée lors du chargement du formulaire
        private void FrmPlan_Load(object sender, EventArgs e)
        {
            // Appel de la méthode pour ajouter des données initiales au DataGridView lors du chargement du formulaire
            addData();
            changerButtonColor();
        }

        // Méthode de gestion des clics sur les cellules du DataGridView
        private void dgv_plans_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vérification que le clic est sur une ligne valide
            if (e.RowIndex != -1)
            {
                // Vérifie si le clic est dans la colonne des boutons
                if (e.ColumnIndex == 5)
                {
                    // Récupère la valeur du bouton sur lequel on a cliqué
                    string buttonValue = dgv_plans.Rows[e.RowIndex].Cells[5].Value.ToString();
                    if (buttonValue == "Résilier")
                    {
                        // Affiche un message de confirmation et supprime la ligne du plan
                        MessageBox.Show("Plan résilié avec succès!");
                        dgv_plans.Rows.RemoveAt(e.RowIndex);
                    }
                    // Ne fait rien si le bouton est "N/A"
                }
                else
                {
                    // Ouvre une nouvelle fenêtre FrmExercice si le clic n'est pas sur la colonne des boutons
                    FrmExercice exercice = new FrmExercice();
                    exercice.MdiParent = this.MdiParent;
                    exercice.WindowState = FormWindowState.Maximized;
                    exercice.Show();
                }
            }
        }

        // Méthode de gestion des clics sur le bouton d'achat
        private void btn_achat_Click(object sender, EventArgs e)
        {
            // Ouvre une nouvelle fenêtre FrmAchatPlan pour l'achat d'un plan
            FrmAchatPlan achatPlan = new FrmAchatPlan();
            achatPlan.ShowDialog();

        }

        public void changerButtonColor()
        {
            // Parcours de tous les contrôles du formulaire
            foreach (Control c in this.Controls)
            {
                // Vérifie si le contrôle est un bouton
                if (c is Button)
                {
                    // Cast du contrôle en bouton
                    Button b = (Button)c;
                    // Changement de la couleur de fond et de la couleur du texte du bouton
                    b.BackColor = Color.Yellow;
                    b.ForeColor = Color.Black;
                }
            }
        }
        
    }
}
