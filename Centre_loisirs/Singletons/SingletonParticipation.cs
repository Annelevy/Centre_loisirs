using Centre_loisirs.Classes;
using Centre_loisirs.Utilitaires;
using Centre_loisirs.NewFolder;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Centre_loisirs.Singletons
{
    internal class SingletonParticipation
    {
        string connectionString;
        ObservableCollection<Participation> listeParticipations;
        static SingletonParticipation instance = null;

        private SingletonParticipation()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
            listeParticipations = new ObservableCollection<Participation>();
        }

        public static SingletonParticipation getInstance()
        {
            if (instance == null)
                instance = new SingletonParticipation();
            return instance;
        }

        public ObservableCollection<Participation> ListeParticipations => listeParticipations;

        
        public async Task chargerParticipationsAdherent(string numero)
        {
            List<Participation> tempListe = new List<Participation>(); // liste temporaire

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText =
                "select p.id_participation, p.id_seance, s.id_activite, a.nom as nom_activite, " +
                "c.nom as nom_categorie, s.date_heure, ifnull(p.note_appreciation, 0) as note " +
                "from participations p " +
                "inner join seances s on p.id_seance = s.id_seance " +
                "inner join activites a on s.id_activite = a.id_activite " +
                "inner join categories c on a.id_categorie = c.id_categorie " +
                "where p.numero_identification = @numero " +
                "order by s.date_heure";
            commande.Parameters.AddWithValue("@numero", numero);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                tempListe.Add(new Participation
                {
                    IdParticipation = r.GetInt32("id_participation"),
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    NomActivite = r.GetString("nom_activite"),
                    NomCategorie = r.GetString("nom_categorie"),
                    DateHeureSeance = r.GetDateTime("date_heure"),
                    Note = r.GetInt32("note")
                });
            }

            listeParticipations.Clear(); 
            foreach (Participation participation in tempListe)
                listeParticipations.Add(participation);
        }
    }
}
