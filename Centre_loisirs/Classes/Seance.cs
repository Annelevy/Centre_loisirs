using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Classes
{
    internal class Seance
    {
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }
        public string NomActivite { get; set; } // pour affichage
        public DateTime DateHeure { get; set; }
        public int PlacesDisponibles { get; set; }
        public int PlacesMax { get; set; }
        public bool EstInscrit { get; set; }

        public string DateHeureFormatee => DateHeure.ToString("dd/MM/yyyy HH:mm");
        public string PlacesDisponiblesAffiche => $"Places disponibles : {PlacesDisponibles}";
        public Visibility VisibiliteInscrire => EstInscrit ? Visibility.Collapsed : Visibility.Visible;
        public Visibility VisibiliteDesinscrire => EstInscrit ? Visibility.Visible : Visibility.Collapsed;
    }
}
