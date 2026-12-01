using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs
{
    internal class Adherent
    {
        public string NumeroIdentification { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Adresse { get; set; }
        public DateTime DateNaissance { get; set; }
        public int Age { get; set; }

        public string NomComplet => $"{Prenom} {Nom}";
        public string DateNaissanceFormatee => DateNaissance.ToString("dd/MM/yyyy");
        public string AgeAffiche => $"{Age} ans";
    }
}
