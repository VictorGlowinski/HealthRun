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
    public partial class FrmMonCompte : Form
    {
        public FrmMonCompte()
        {
            InitializeComponent();
        }

        private void btn_accueil_Click(object sender, EventArgs e)
        {
            //retour à l'accueil
            FrmAccueil accueil = FrmAccueil.Instance;
            this.Close();
            accueil.Show();
        }

        private void FrmMonCompte_Load(object sender, EventArgs e)
        {
            // lors du chargement de la page on change la couleur des boutons
            changeButtonColor();
        }

        // méthode permettant de changer la couleur des boutons
        private void changeButtonColor()
        {
            // parcours de tous les boutons de la page pour changer leur couleur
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

        // méthode permettant de changer les informations du compte
        private void btn_modifier_Click(object sender, EventArgs e)
        {
            // on rend les champs modifiables
            txt_adresse.ReadOnly = false;
            txt_email.ReadOnly = false;
            txt_nom.ReadOnly = false;
            txt_prenom.ReadOnly = false;
            txt_tel.ReadOnly = false;
            cmb_niv_fit.Enabled = true;
            btn_terminer.Visible = true;
        }

        // méthode permettant de terminer la modification des informations
        private void btn_terminer_Click(object sender, EventArgs e)
        {
            // on rend les champs non modifiables
            txt_adresse.ReadOnly = true;
            txt_email.ReadOnly = true;
            txt_nom.ReadOnly = true;
            txt_prenom.ReadOnly = true;
            txt_tel.ReadOnly = true;
            cmb_niv_fit.Enabled = false;
            btn_terminer.Visible = false;
        }

       
    }
}
