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
    public partial class FrmContact : Form
    {
        public FrmContact()
        {
            InitializeComponent();
        }

        private void btn_accueil_Click(object sender, EventArgs e)
        {
            //retour à l'accueil
            FrmAccueil accueil = FrmAccueil.Instance; //instanciation de l'accueil
            this.Close(); //fermeture de la page actuelle
            accueil.Show(); //affichage de l'accueil
        }

        private void FrmContact_Load(object sender, EventArgs e)
        {

        }

        private void lbl_questions_Click(object sender, EventArgs e)
        {

        }
    }
}
