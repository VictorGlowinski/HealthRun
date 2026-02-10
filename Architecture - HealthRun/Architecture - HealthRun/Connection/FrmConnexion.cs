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
    public partial class FrmConnexion : Form
    {
        public FrmConnexion()
        {
            InitializeComponent();          
        }

        // Méthode pour vérifier si l'utilisateur a entré les bonnes informations de connexion
        private void btn_connexion_Click(object sender, EventArgs e)
        {           
            // insertion de données brut pour simuler une connexion
            String username = txt_utilisateur.Text;
            String password = txt_mdp.Text;
            if (username == "1" && password == "1")
            {
                this.DialogResult = DialogResult.OK; // Si les informations sont correctes, définissez le résultat de dialogue de FrmConnexion à OK pour lancer FrmAccueil ou FrmMdiCompte.
                SessionManager.isLogged = true; // la variable isLogged de SessionManager passe à true pour indiquer que l'utilisateur est connecté.
                FrmAccueil frmAccueil = FrmAccueil.Instance;
                frmAccueil.UpdateLoginButtonText();
                
            }        
        }
        
   private void btn_creation_compte_Click(object sender, EventArgs e)
        {
            // Si l'utilisateur clique sur le bouton Créer un compte, FrmCreationCompte s'ouvre.
            FrmCreationCompte frmCreationCompte = new FrmCreationCompte();
            var result = frmCreationCompte.ShowDialog();
            
            // Si l'utilisateur a réussi à créer un compte, le résultat de dialogue de FrmConnexion passe à OK pour lancer FrmAccueil.
            if (result == DialogResult.OK)
            {            
                SessionManager.isLogged = true; // la variable isLogged de SessionManager passe à true pour indiquer que l'utilisateur est connecté.
                this.DialogResult = DialogResult.OK;
                FrmMdiCompte frmMonCompte = FrmMdiCompte.Instance;          
            }
        }

        // Label qui permet a l'utilisateur de continuer en tant qu'invité
        private void llb_invite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // On laisse le isLogged à false pour indiquer que l'utilisateur n'est pas connecté
            SessionManager.isLogged = false;
            this.DialogResult = DialogResult.OK;
        }

        // Méthode qui permet d'appeler d'autres methodes lors du chargement de la page
        private void FrmConnexion_Load(object sender, EventArgs e)
        {
            changerButtonColor();
        }

        // Méthode qui permet de changer la couleur des boutons
        public void changerButtonColor()
        {
            // Parcourir les controls de la page et changer la couleur des boutons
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
