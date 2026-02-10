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
    public partial class FrmMdiCompte : Form
    {
        public FrmMdiCompte()
        {
            InitializeComponent();
            this.KeyPreview = true; // Pour gérer l'événement KeyDown
            this.KeyDown += new KeyEventHandler(FrmMdiCompte_KeyDown); // Pour gérer l'événement KeyDown

        }
        // Singleton pour n'avoir qu'une seule instance de la page
        private static FrmMdiCompte instance;
        public static FrmMdiCompte Instance
        {
            get
            {
                if (instance == null || instance.IsDisposed)
                {
                    instance = new FrmMdiCompte();
                }
                return instance;
            }
        }

        //méthode qui permet de quitter l'application en appuyant sur la touche Echap
        private void FrmMdiCompte_KeyDown(object sender, KeyEventArgs e)
        {
            // Si l'utilisateur appuie sur la touche Echap
            if (e.KeyCode == Keys.Escape)
            {
                // Afficher un message de confirmation
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir quitter ?", "Quitter", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                // Si l'utilisateur clique sur OK on ferme l'application
                if (result == DialogResult.OK)
                {
                    this.Close();
                }

                e.Handled = true; // Pour éviter de déclencher l'événement KeyDown sur le formulaire parent
            }
        }

        private void ProgressionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmProgression et l'afficher
            FrmProgression progression = new FrmProgression();
            progression.MdiParent = this;
            progression.WindowState = FormWindowState.Maximized;
            progression.Show();
        }

        

        private void objectifsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmObjectif et l'afficher
            FrmObjectif objectif = new FrmObjectif();
            objectif.MdiParent = this;
            objectif.WindowState = FormWindowState.Maximized;
            objectif.Show();
            
        }

        private void plansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmPlan et l'afficher
            FrmPlan plan = new FrmPlan();
            plan.MdiParent = this;
            plan.WindowState = FormWindowState.Maximized;
            plan.Show();
        }

        private void tsmi_accueil_Click(object sender, EventArgs e)
        {
            // Rediriger vers la page d'accueil
            if (SessionManager.isLogged )
            {
                //si l'utilisateur est connecté alors on affiche l'accueil
                FrmAccueil accueil = FrmAccueil.Instance;
                accueil.Focus();
                if (accueil.Visible == false)
                {
                    accueil.Show();
                }
            }
            //sinon on affiche la page de connexion
            
            else
            {
                FrmAccueil accueil = FrmAccueil.Instance;
                accueil.Show();
                this.Close();
            }
            
        }

        private void FrmMonCompte_Load(object sender, EventArgs e)
        {
            // Créer une instance de FrmProgression et l'afficher
            // Lors du chargement de la page on commence par ouvrir la page de progression
            // Car c'est elle qui contient le plus d'informations
            FrmProgression progression = new FrmProgression();
            progression.MdiParent = this;
            progression.WindowState = FormWindowState.Maximized;
            progression.Show();
            changeControls();
            CustomizeMenuStrip();
            
        }

        private void monCompteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmMonCompte et l'afficher
            FrmMonCompte compte = new FrmMonCompte();
            compte.MdiParent = this;
            compte.WindowState = FormWindowState.Maximized;
            compte.Show();
        }

        private void commentairesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmCommentaire et l'afficher
            FrmCommentaire comm = new FrmCommentaire();
            comm.MdiParent = this;
            comm.WindowState = FormWindowState.Maximized;
            comm.Show();
        }

        

        private void paiementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmPaiement et l'afficher
            FrmPaiement paiement = new FrmPaiement();
            paiement.MdiParent = this;
            paiement.WindowState = FormWindowState.Maximized;
            paiement.Show();
        }

        private void CustomizeMenuStrip()
        {
            // Supposons que votre MenuStrip s'appelle menuStrip1. Ajustez selon le nom réel.
            menuStrip1.RenderMode = ToolStripRenderMode.Professional; // Pour un look plus poli
            menuStrip1.BackColor = Color.Beige; // Couleur de fond
            menuStrip1.ForeColor = Color.Black; // Couleur du texte

            // Changer la police de tous les ToolStripMenuItems
            foreach (ToolStripMenuItem topLevelMenu in menuStrip1.Items)
            {
                topLevelMenu.Font = new Font("DejaVu Serif", 10, FontStyle.Regular); // Changer la police, la taille et le style

                // Appliquer les modifications à tous les sous-menus
                foreach (ToolStripItem menuItem in topLevelMenu.DropDownItems)
                {
                    menuItem.Font = new Font("DejaVu Serif", 9, FontStyle.Regular); // Sous-menus avec une police différente

                    // Pour ajouter des images aux éléments de menu, vous pouvez le faire ici
                    // menuItem.Image = VotreImage;
                }
            }
        }

        private void changeControls()
        {
            // Parcours de tous les contrôles du formulaire
            //afin de changer la couleur des boutons et des labels
            foreach (Control control in this.Controls)
            {
                //si cest la form accueil qui est affichée alors le menu strip est blanc et le fond est orange
                control.BackColor = Color.Orange;

                if (control is Label)
                {
                    control.ForeColor = Color.Black;
                    control.BackColor = Color.Orange;
                    control.Font = new Font("DejaVu Serif", 45, FontStyle.Regular);
                }
                if (control is Button)
                {
                    control.BackColor = Color.Teal;
                    control.ForeColor = Color.Black;
                    control.Font = new Font("DejaVu Serif", 10, FontStyle.Regular);
                }
            }
        }

       //méthode qui permet de changer la taille de la fenêtre

        private void tsmi_900x600_Click(object sender, EventArgs e)
        {
            this.Size = new Size(900, 600);
        }
        //méthode qui permet de changer la taille de la fenêtre

        private void tsmi_1050x700_Click(object sender, EventArgs e)
        {
            this.Size = new Size(1050, 700);
        }

        //méthode qui permet de changer la taille de la fenêtre

        private void tsmi_1200x700_Click(object sender, EventArgs e)
        {
            this.Size = new Size(1200, 700);
        }

        
    }
}
