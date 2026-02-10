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
    public partial class FrmAccueil : Form
    {
        private FrmAccueil()
        {
            InitializeComponent();
            this.KeyPreview = true; // Permet d'intercepter les touches avant les contrôles
            this.KeyDown += new KeyEventHandler(FrmAccueil_KeyDown); // Gestionnaire pour les touches
        }
        private static FrmAccueil instance;
        public static FrmAccueil Instance
        {
            // Singleton pour empêcher la création de plusieurs instances de la même fenêtre
            get
            {
                if (instance == null || instance.IsDisposed)
                {
                    instance = new FrmAccueil();
                }
                return instance;
            }
        }

        private void tsmi_accueil_Click(object sender, EventArgs e)
        {
            // Fermer toutes les fenêtres enfants
            foreach (Form form in this.MdiChildren)
            {
                form.Close();
            }
            pic_logo.Visible = true;
        }

        private void tsmi_fonctionnalite_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmFonctionnalite et l'afficher
            FrmFonctionnalite fonctionnalite = new FrmFonctionnalite();
            fonctionnalite.MdiParent = this;
            fonctionnalite.WindowState = FormWindowState.Maximized;
            fonctionnalite.Show();

            afficherImage();
        }

        private void FrmAccueil_Load(object sender, EventArgs e)
        {
            // Personnalisation de la barre de menu
            UpdateLoginButtonText();
            changeControls();
            CustomizeMenuStrip();
            resolutionBase();
        }

        private void tsmi_tarifs_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmTarif et l'afficher
            FrmTarif tarif = new FrmTarif();
            tarif.MdiParent = this;
            tarif.WindowState = FormWindowState.Maximized;
            tarif.Show();
            afficherImage();
        }

        private void tsmi_FAQ_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmFAQ et l'afficher
            FrmFAQ faq = new FrmFAQ();
            faq.MdiParent = this;
            faq.WindowState = FormWindowState.Maximized;
            faq.Show();
            afficherImage();
        }

        private void tsmi_contact_Click(object sender, EventArgs e)
        {
            // Créer une instance de FrmContact et l'afficher
            FrmContact contact = new FrmContact();
            contact.MdiParent = this;
            contact.WindowState = FormWindowState.Maximized;
            contact.Show();
            afficherImage();
        }

        public void UpdateLoginButtonText()
        {
            // Mettre à jour le texte du bouton de connexion
            tsmi_mon_compte.Text = SessionManager.isLogged ? "Mon Compte" : "Se Connecter";
            tsmi_deconnecter.Visible = SessionManager.isLogged;
        }

        private void tsmi_deconnecter_Click(object sender, EventArgs e)
        {
            // Déconnexion
            if (SessionManager.isLogged)
            {
                SessionManager.isLogged = false;
                UpdateLoginButtonText();
                FrmMdiCompte compte = FrmMdiCompte.Instance;
                FrmAccueil accueil = FrmAccueil.Instance;
                if (compte.Visible)
                {
                    compte.Visible = false;
                }
            }
        }

        private void afficherImage()
        {
            // Afficher le logo si aucune fenêtre enfant n'est ouverte
            FrmAccueil accueil = FrmAccueil.Instance;
            foreach (Form form in accueil.MdiChildren)
            {
                if (form != accueil)
                {
                    pic_logo.Visible = false;
                }
            }
        }

        private void CustomizeMenuStrip()
        {
            // Personnalisation de la barre de menu
            mns_accueil.RenderMode = ToolStripRenderMode.Professional;
            mns_accueil.BackColor = Color.Beige;
            mns_accueil.ForeColor = Color.Black;

            foreach (ToolStripMenuItem topLevelMenu in mns_accueil.Items)
            {
                topLevelMenu.Font = new Font("DejaVu Serif", 10, FontStyle.Regular);
                foreach (ToolStripItem menuItem in topLevelMenu.DropDownItems)
                {
                    menuItem.Font = new Font("DejaVu Serif", 9, FontStyle.Regular);
                }
            }
        }

        private void changeControls()
        {
            // Personnalisation des contrôles
            foreach (Control control in this.Controls)
            {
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

        private void FrmAccueil_KeyDown(object sender, KeyEventArgs e)
        {
            // Gestion des touches
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir quitter ?", "Quitter", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.OK)
                {
                    this.Close();
                }
                e.Handled = true;
            }
        }

        private void tsmi_900x600_Click(object sender, EventArgs e)
        {
            // Personnalisation de la résolution
            this.Size = new Size(900, 600);
        }

        private void tsmi_1050x700_Click(object sender, EventArgs e)
        {
            // Personnalisation de la résolution
            this.Size = new Size(1050, 700);
        }

        private void tsmi_1200x720_Click(object sender, EventArgs e)
        {
            // Personnalisation de la résolution
            this.Size = new Size(1200, 720);
        }

        private void resolutionBase()
        {
            // la taille de la fenêtre est à cette taille par défaut
            this.Size = new Size(900, 600);
        }

        private void tsmi_mon_compte_Click(object sender, EventArgs e)
        {
            // Rediriger vers la page de connexion ou de compte
            if (SessionManager.isLogged)
            {
                FrmMdiCompte compte = FrmMdiCompte.Instance;
                compte.Show();
                compte.Focus();
            }
            else
            {
                FrmConnexion connexion = new FrmConnexion();
                connexion.ShowDialog();
            }
        }
    }
}
