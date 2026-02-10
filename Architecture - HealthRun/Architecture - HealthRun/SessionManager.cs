using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Architecture___HealthRun
{
    // Cette classe permet de gérer la session de l'utilisateur
    // Elle permet de savoir si l'utilisateur est connecté ou non en renvoyant un booléen
    public static class SessionManager
    {
        public static bool isLogged { get; set; } = false; 
    }
}
