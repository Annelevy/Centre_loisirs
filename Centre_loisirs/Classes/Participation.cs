using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Classes
{
    class Participation
    {
        public int IdParticipation { get; set; }
        public string NumeroIdentification { get; set; }
        public int IdSeance { get; set; }
        public int? NoteAppreciation { get; set; }
        public DateTime DateInscription { get; set; }
    }
}
