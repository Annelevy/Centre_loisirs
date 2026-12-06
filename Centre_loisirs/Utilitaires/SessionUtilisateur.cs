using Centre_loisirs.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Utilitaires
{
    internal class SessionUtilisateur
    {
        public static Adherent AdherentConnecte { get; private set; }
        public static string AdministrateurConnecte { get; private set; } 

        public static bool EstAdherent => AdherentConnecte != null;
        public static bool EstAdministrateur => AdministrateurConnecte != null;
        public static bool EstConnecte => EstAdherent || EstAdministrateur;

        
        public static string Description
        {
            get
            {
                if (EstAdherent)
                    return $"Adhérent : {AdherentConnecte.Prenom} {AdherentConnecte.Nom}";
                if (EstAdministrateur)
                    return $"Administrateur : {AdministrateurConnecte}";
                return "Visiteur (non connecté)";
            }
        }

       
        public static bool ConnecterAdherent(Adherent adherent)
        {
            if (EstConnecte)
                return false;
            AdherentConnecte = adherent;
            return true;
        }

        public static bool ConnecterAdministrateur(string nomUtilisateur)
        {
            if (EstConnecte)
                return false;
            AdministrateurConnecte = nomUtilisateur;
            return true;
        }

        public static void Deconnecter()
        {
            AdherentConnecte = null;
            AdministrateurConnecte = null;
        }
    }
}
