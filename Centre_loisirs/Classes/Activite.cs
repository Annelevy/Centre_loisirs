using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Classes
{
    internal class Activite
    {
        public int IdActivite { get; set; }
        public string Nom { get; set; }
        public int IdCategorie { get; set; }
        public string Categorie { get; set; } // pour affichage
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public string ImageUrl { get; set; }
        public double NoteMoyenne { get; set; } // pour affichage
    }
}
