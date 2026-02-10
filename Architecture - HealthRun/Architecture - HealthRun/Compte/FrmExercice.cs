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
    public partial class FrmExercice : Form
    {
        public FrmExercice()
        {
            InitializeComponent();
        }

        private void dgv_exercice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // ouverture de la fenêtre de commentaire
            FrmAjoutComm commentaire = new FrmAjoutComm();
            commentaire.MdiParent = this.MdiParent;
            commentaire.WindowState = FormWindowState.Maximized;
            commentaire.Show();
        }
        public void ShowMessage()
        {
            // méthode publique permettant dêtre appelée depuis FrmCommentaire pour changer le contenu du message et indiquer à l'utilisateur de cliquer sur un exercice
            lbl_afficherMessage.Text = "Cliquez sur un exercice afin d'y laissé un commentaire";
            lbl_afficherMessage.ForeColor = Color.Red;
        }

        

        private void FrmExercice_Load(object sender, EventArgs e)
        {
            //lors du chargement de la page, on ajoute des données
            addData();
            //on efface le message
            lbl_afficherMessage.Text = "";
        }

        private void addData()
        {
            //ajout de données dans le tableau
            dgv_exercice.Rows.Add("Modéré", "10.04.2024", "Très bon exercice", 30 + "min");
        }

        private void lbl_afficherMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
