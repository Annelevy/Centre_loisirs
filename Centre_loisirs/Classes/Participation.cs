using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Classes
{
    internal class Participation
    {
        public int IdParticipation { get; set; }
        public int IdSeance { get; set; }
        public int IdActivite { get; set; }
        public string NomActivite { get; set; }
        public string NomCategorie { get; set; }
        public DateTime DateHeureSeance { get; set; }
        public int Note { get; set; } 

        
        public string DateHeureTexte => DateHeureSeance.ToString("dddd d MMMM yyyy 'à' HH:mm");
        public string NoteTexte => Note > 0 ? $"{Note} / 5" : "Pas encore noté";
    }
}
