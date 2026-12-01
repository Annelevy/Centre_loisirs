using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs
{
    internal class SessionUtilisateur
    {
        public static bool EstConnecte { get; private set; }
        public static bool EstAdmin { get; private set; }
        public static string Identifiant { get; private set; }
        public static string NomAffiche { get; private set; }

        public static void connecterAdmin(string nomUtilisateur)
        {
            EstConnecte = true;
            EstAdmin = true;
            Identifiant = nomUtilisateur;
            NomAffiche = nomUtilisateur;
        }

        public static void connecterAdherent(string numero, string nomComplet)
        {
            EstConnecte = true;
            EstAdmin = false;
            Identifiant = numero;
            NomAffiche = nomComplet;
        }

        public static void deconnecter()
        {
            EstConnecte = false;
            EstAdmin = false;
            Identifiant = null;
            NomAffiche = null;
        }
    }
}
