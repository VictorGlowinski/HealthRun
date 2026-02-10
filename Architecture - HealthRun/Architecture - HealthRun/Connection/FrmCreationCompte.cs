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
    public partial class FrmCreationCompte : Form
    {
        public FrmCreationCompte()
        {
            InitializeComponent();
            
        }

        // Quand le bouton créer est cliqué cette méthode est appelée
        private void btn_creer_Click(object sender, EventArgs e)
        {
            // Si un des champs est vide on affiche un message d'erreur
            // il faut tester que tous les champs soient remplis pour pouvoir créer un compte
            if (txt_nom.Text == "" || txt_prenom.Text == "" || txt_mail.Text == "" || txt_mdp.Text == "" || txt_confirmer_mdp.Text == "" || txt_tel.Text == "" || ckl_niv_fit.CheckedItems.Count == 0)
            {
                MessageBox.Show("Veuillez remplir tous les champs", "Erreur");
                return;
            }
            // si les mots de passe ne correspondent pas on affiche un message d'erreur
            else
            {
                if (txt_mdp.Text != txt_confirmer_mdp.Text)
                {
                    MessageBox.Show("Les mots de passe ne correspondent pas");
                    return;
                }
                // si le compte est créé avec succès on affiche un message de succès
                else
                {
                    MessageBox.Show("Compte créé avec succès");
                    this.DialogResult = DialogResult.OK; // on retourne un résultat positif
                    SessionManager.isLogged = true;
                    FrmAccueil frmAccueil = FrmAccueil.Instance;
                    frmAccueil.UpdateLoginButtonText(); // on met à jour le texte du bouton de connexion
                    this.Close();
                }

            }

        }

        private void FrmCreationCompte_Load(object sender, EventArgs e)
        {
            changeControls();
        }

        private void changeControls()
        {
            
            foreach (Control c in this.Controls)
            {
                
                if (c is TextBox)
                {
                    TextBox t = (TextBox)c;               
                    t.ForeColor = Color.Black;
                    c.Font = new Font("DejaVu Serif", 8, FontStyle.Regular);
                }
                if (c is Label)
                {
                    c.Font = new Font("DejaVu Serif", 8, FontStyle.Regular);
                }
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
