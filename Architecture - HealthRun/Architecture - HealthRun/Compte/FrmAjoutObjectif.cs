using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Architecture___HealthRun
{
    
    public partial class FrmAjoutObjectif : Form
    {
        // Constructeur de la classe
        public FrmAjoutObjectif()
        {
            InitializeComponent();  
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            FrmObjectif objectif = new FrmObjectif();  // Création d'une nouvelle instance de FrmObjectif
            this.Close();  // Fermeture du formulaire actuel
        }

        // Gestionnaire d'événements pour le clic sur le bouton d'ajout d'un nouvel objectif
        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            FrmObjectif objectif = new FrmObjectif();  // Création d'une nouvelle instance de FrmObjectif
            var description = txt_desc_objectif.Text;  // Récupération de la description de l'objectif
            var date_debut = dtp_date_debut.Value;  // Récupération de la date de début
            var date_fin = dtp_date_fin.Value;  // Récupération de la date de fin
            var statut = "En cours";  // Définition du statut de l'objectif

            // Vérification si la date de début est supérieure à la date de fin
            if (date_debut > date_fin)
            {
                MessageBox.Show("Erreur, la date de début ne peut pas être plus grande que la date de fin", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;  // Annulation de l'ajout si les dates sont incorrectes
            }

            objectif.ajouterObjectif(description, date_debut, date_fin, statut);  // Appel de la méthode pour ajouter un objectif
            this.Close();  // Fermeture du formulaire après l'ajout
        }

        // Gestionnaire d'événements pour le changement de valeur de la date de début
        private void dtp_date_debut_ValueChanged(object sender, EventArgs e)
        {
            dtp_date_debut.MinDate = DateTime.Now;  // Empêche la sélection d'une date antérieure à aujourd'hui
        }

        // Gestionnaire d'événements pour le chargement du formulaire
        private void FrmAjoutObjectif_Load(object sender, EventArgs e)
        {
            changeButtonColor();  // Appel à la méthode pour changer la couleur des boutons
        }

        // Méthode pour changer la couleur des boutons sur le formulaire
        private void changeButtonColor()
        {
            foreach (Control c in this.Controls)  // Boucle sur tous les contrôles du formulaire
            {
                if (c is Button)  // Si le contrôle est un bouton
                {
                    Button b = (Button)c;
                    b.BackColor = Color.Yellow;  // Définition de la couleur de fond en jaune
                    b.ForeColor = Color.Black;  // Définition de la couleur du texte en noir
                }
            }
        }
    }
}
