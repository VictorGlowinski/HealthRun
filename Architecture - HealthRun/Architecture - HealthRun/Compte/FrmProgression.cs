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
    public partial class FrmProgression : Form
    {
        public FrmProgression()
        {
            InitializeComponent();
        }

        private void btn_ajout_Click(object sender, EventArgs e)
        {
            // lorsqu'on clique sur le bouton ajouter, on ajoute une ligne dans le tableau
            dgv_progression.Rows.Add("10.03.2024", "5km", "2000", "28min");
        }

        // appel du méthode qui permet de changer la couleur des boutons lors du chargement de la page
        private void FrmProgression_Load(object sender, EventArgs e)
        {
            changerButtonCouleur();
        }
        
        private void changerButtonCouleur()
        {
            // méthode permettant de changer la couleur des boutons
            // parcours de tous les contrôles de la page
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
