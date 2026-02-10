using System;
using System.Windows.Forms;

namespace Architecture___HealthRun
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Présente le formulaire de connexion en premier.
            using (FrmConnexion loginForm = new FrmConnexion())
            {
                DialogResult loginResult = loginForm.ShowDialog();
                // Si l'utilisateur se connecte avec succès, ou si la création du compte est réussie, on affiche FrmAccueil.
                if (loginResult == DialogResult.OK)
                {
                    if (SessionManager.isLogged)
                    {
                        //Si la variable globale isLogged est true, on affiche FrmProgression.
                        Application.Run(FrmMdiCompte.Instance);
                    }
                    else
                    {
                        //Si l'utilisateur ne s'est pas connecté avec son compte, on affiche FrmAccueil.
                        Application.Run(FrmAccueil.Instance);
                    }       
                }
                else
                {
                    // Si l'utilisateur annule le formulaire de connexion, on ferme l'application.
                    Application.Exit();
                }
            }
        }
    }
}
