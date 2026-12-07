using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Classes
{
    internal class Adherent
    {
        public string NumeroIdentification { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Adresse { get; set; }
        public DateTime DateNaissance { get; set; }
        public int Age { get; set; }

        
        public string DateNaissanceTexte => DateNaissance.ToString("dd MMMM yyyy");

        public override string ToString() => $"{NumeroIdentification} - {Prenom} {Nom}";
        public string NomComplet => $"{Prenom} {Nom}";
    }
}

