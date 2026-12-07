using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        public string Categorie { get; set; }
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public string ImageUrl { get; set; }
        public decimal NoteMoyenne { get; set; }

        public string NoteMoyenneAffiche => NoteMoyenne > 0 ? $"{NoteMoyenne:0.00}/5" : "Aucune note";
        public string NomCombobox => $"{Categorie} - {Nom}";
        public ObservableCollection<Seance> Seances { get; set; } = new ObservableCollection<Seance>();
    }
}
