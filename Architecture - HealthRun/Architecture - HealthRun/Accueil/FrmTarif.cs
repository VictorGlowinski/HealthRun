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
    public partial class FrmTarif : Form
    {
        public FrmTarif()
        {
            InitializeComponent();
            changeControls();
                     
        }

        private void FrmTarif_Load(object sender, EventArgs e)
        {

        }

        
        private void changeControls()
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

        private void btn_abo_menusel_Click(object sender, EventArgs e)
        {
         // on fait un test pour savoir l'utilisateur est connecté  
            if (SessionManager.isLogged)
            {
                // S'il est connecté on affiche un message de confirmation
                MessageBox.Show("Vous avez souscrit à l'abonnement mensuel", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);    
                // On désactive les boutons d'abonnement car on ne peut pas s'abonner plusieurs fois
                btn_abo_menusel.Enabled = false;
                btn_abo_annuel.Enabled = false;
                // On change le texte du bouton unitaire
                btn_unitaire.Text = "Commander un plan !";
                lbl_unitaire.Text = "Le plan ne vous coûte rien car vous vous êtes abonné !";
            }
            else
            {
                // Si l'utilisateur n'est pas connecté on lui demande de se connecter
                FrmConnexion connexion = new FrmConnexion();
                connexion.ShowDialog();
            }
        }

        private void btn_abo_annuel_Click(object sender, EventArgs e)
        {
           // on fait un test pour savoir l'utilisateur est connecté
            if (SessionManager.isLogged)
            {
                // S'il est connecté on affiche un message de confirmation
                MessageBox.Show("Vous avez souscrit à l'abonnement annuel", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btn_abo_annuel.Enabled = false;
                btn_abo_menusel.Enabled = false;
                // On change le texte du bouton unitaire
                btn_unitaire.Text = "Commander un plan !";
                lbl_unitaire.Text = "Le plan ne vous coûte rien car vous vous êtes abonné !";
            }
            else
            {
                // Si l'utilisateur n'est pas connecté on lui demande de se connecter
                FrmConnexion connexion = new FrmConnexion();
                connexion.ShowDialog();
            }
        }

        private void btn_unitaire_Click(object sender, EventArgs e)
        {
            // on fait un test pour savoir l'utilisateur est connecté
            if (SessionManager.isLogged)
            {
                // S'il est connecté on affiche un message de confirmation
                FrmAchatPlan achat = new FrmAchatPlan();
                achat.ShowDialog();
            }
            else
            {
                //sinon on lui demande de se connecter
                FrmConnexion connexion = new FrmConnexion();
                connexion.ShowDialog();
            }
        }

        private void lbl_abo_annuel_Click(object sender, EventArgs e)
        {

        }

        private void lbl_unitaire_Click(object sender, EventArgs e)
        {

        }

        

    }
}
