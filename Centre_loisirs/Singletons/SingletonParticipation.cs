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
        ObservableCollection<Seance> listeSeancesActivite;
        static SingletonParticipation instance = null;

        private SingletonParticipation()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
            listeParticipations = new ObservableCollection<Participation>();
            listeSeancesActivite = new ObservableCollection<Seance>();
        }

        public static SingletonParticipation getInstance()
        {
            if (instance == null)
                instance = new SingletonParticipation();
            return instance;
        }

        public ObservableCollection<Participation> ListeParticipations => listeParticipations;
        public ObservableCollection<Seance> ListeSeancesActivite => listeSeancesActivite;

        
        public async Task chargerParticipationsAdherent(string numero)
        {
            List<Participation> tempListe = new List<Participation>(); 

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

        
        public async Task chargerSeancesActivite(int idActivite, string numero)
        {
            List<Seance> tempListe = new List<Seance>(); 

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText =
                "select s.id_seance, s.id_activite, a.nom as nom_activite, s.date_heure, " +
                "s.places_disponibles, s.places_max, " +
                "(select count(*) from participations p " +
                " where p.id_seance = s.id_seance and p.numero_identification = @numero) as est_inscrit " +
                "from seances s " +
                "inner join activites a on s.id_activite = a.id_activite " +
                "where s.id_activite = @idActivite " +
                "order by s.date_heure";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@idActivite", idActivite);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                tempListe.Add(new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    NomActivite = r.GetString("nom_activite"),
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max"),
                    EstInscrit = r.GetInt32("est_inscrit") > 0
                });
            }

            listeSeancesActivite.Clear(); 
            foreach (Seance seance in tempListe)
                listeSeancesActivite.Add(seance);
        }

       
        public async Task inscrireAdherent(string numero, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_inscrire_adherent(@numero, @idSeance)";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }

        
        public async Task annulerInscription(string numero, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_annuler_inscription(@numero, @idSeance)";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }

        
        public async Task noterActivite(string numero, int idActivite, int note)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_noter_activite(@numero, @idActivite, @note)";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@note", note);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }

       
        public async Task<int> obtenirNoteAdherent(string numero, int idActivite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select ifnull(max(p.note_appreciation), 0) from participations p " +
                                   "inner join seances s on p.id_seance = s.id_seance " +
                                   "where p.numero_identification = @numero and s.id_activite = @idActivite";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@idActivite", idActivite);

            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            return res is not null ? Convert.ToInt32(res) : 0;
        }
    }
}
