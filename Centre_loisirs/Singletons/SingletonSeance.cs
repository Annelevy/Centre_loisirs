using Centre_loisirs.Classes;
using Centre_loisirs.NewFolder;
using Centre_loisirs.Utilitaires;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Singletons
{
    internal class SingletonSeance
    {
        string connectionString;
        ObservableCollection<Seance> listeSeances;

        static SingletonSeance instance = null;

        private SingletonSeance()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
            listeSeances = new ObservableCollection<Seance>();
        }

        public static SingletonSeance getInstance()
        {
            if (instance == null)
                instance = new SingletonSeance();

            return instance;
        }

        public ObservableCollection<Seance> ListeSeances => listeSeances;

        //Affichage dans page de choix de séance
        public async Task<List<Activite>> getSeancesGroupeesParActivite()
        {
            var dictionnaire = new Dictionary<int, Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select s.*, a.nom as nom_activite, a.id_categorie
                from seances s
                inner join activites a on s.id_activite = a.id_activite
                order by a.nom, s.date_heure";

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                int idActivite = r.GetInt32("id_activite");

                if (!dictionnaire.ContainsKey(idActivite))
                {
                    dictionnaire[idActivite] = new Activite
                    {
                        IdActivite = idActivite,
                        Nom = r.GetString("nom_activite"),
                        IdCategorie = r.GetInt32("id_categorie")
                    };
                }

                var seance = new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = idActivite,
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max")
                };

                dictionnaire[idActivite].Seances.Add(seance);

                string numero = SessionUtilisateur.AdherentConnecte?.NumeroIdentification;
                if (!string.IsNullOrEmpty(numero))
                    seance.EstInscrit = await estInscritASeance(numero, seance.IdSeance);
            }

            return dictionnaire.Values.ToList();
        }

        //Affichage dans la page détails séance
        public async Task<Seance> getSeance(int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select s.*, a.nom as nom_activite
                from seances s
                inner join activites a on s.id_activite = a.id_activite
                where s.id_seance = @id";
            commande.Parameters.AddWithValue("@id", idSeance);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                return new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max"),
                    NomActivite = r.GetString("nom_activite")
                };
            }
            return null;
        }

        //Affichage séances d'une activité (dans la page détails d'une activité
        //Places dispo
        public async Task<List<Seance>> getSeancesDisponibles(int idActivite)
        {
            List<Seance> liste = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_seances_disponibles(@id)";
            commande.Parameters.AddWithValue("@id", idActivite);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max")
                });
            }
            return liste;
        }

        //Pleines
        public async Task<List<Seance>> getSeancesPleines(int idActivite)
        {
            List<Seance> liste = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select * from seances where id_activite = @id and places_disponibles = 0";
            commande.Parameters.AddWithValue("@id", idActivite);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max")
                });
            }
            return liste;
        }

        //Affichage participants d'une séance
        public async Task<List<Adherent>> getParticipantsSeance(int idSeance)
        {
            List<Adherent> liste = new List<Adherent>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select a.numero_identification, a.prenom, a.nom
                from participations p
                inner join adherents a on p.numero_identification = a.numero_identification
                where p.id_seance = @id";
            commande.Parameters.AddWithValue("@id", idSeance);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Adherent
                {
                    NumeroIdentification = r.GetString("numero_identification"),
                    Prenom = r.GetString("prenom"),
                    Nom = r.GetString("nom")
                });
            }
            return liste;
        }

        //Inscription
        public async Task<bool> inscrireAdherent(string numeroIdentification, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_inscrire_adherent(@numero, @idSeance)";
            commande.Parameters.AddWithValue("@numero", numeroIdentification);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> noterSeance(string numeroIdentification, int idSeance, int note)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select id_activite from seances where id_seance = @id";
            commande.Parameters.AddWithValue("@id", idSeance);
            await con.OpenAsync();
            int idActivite = Convert.ToInt32(await commande.ExecuteScalarAsync());

            commande.Parameters.Clear();
            commande.CommandText = "call sp_noter_activite(@numero, @idActivite, @note)";
            commande.Parameters.AddWithValue("@numero", numeroIdentification);
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@note", note);

            int i = await commande.ExecuteNonQueryAsync();
            return i > 0;
        }

        public async Task<bool> estInscritASeance(string numero, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from participations where numero_identification = @numero and id_seance = @id";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@id", idSeance);

            await con.OpenAsync();
            var result = await commande.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }

        public async Task<bool> desinscrireAdherent(string numeroIdentification, int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "call sp_annuler_inscription(@numero, @idSeance)";
            commande.Parameters.AddWithValue("@numero", numeroIdentification);
            commande.Parameters.AddWithValue("@idSeance", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
            return true;
        }

        //Ajout
        public async Task ajouterSeance(int idActivite, DateTime dateHeure, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                insert into seances (id_activite, date_heure, places_disponibles, places_max) 
                values (@idActivite, @dateHeure, @placesMax, @placesMax);
                select last_insert_id();";
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@dateHeure", dateHeure);
            commande.Parameters.AddWithValue("@placesMax", placesMax);

            await con.OpenAsync();
            int nouvelId = Convert.ToInt32(await commande.ExecuteScalarAsync());

            if (nouvelId > 0)
            {
                Seance seance = new Seance
                {
                    IdSeance = nouvelId,
                    IdActivite = idActivite,
                    DateHeure = dateHeure,
                    PlacesDisponibles = placesMax,//même nb de places dispos que de places max au départ
                    PlacesMax = placesMax
                };

                listeSeances.Add(seance);
            }
        }

        //Modification
        public async Task modifierSeance(int idSeance, DateTime dateHeure, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;

            //S'assurer que le nb de places max est cohérent
            commande.CommandText = "call sp_modifier_places_seance(@idSeance, @placesMax)";
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            commande.Parameters.AddWithValue("@placesMax", placesMax);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            commande.Parameters.Clear();
            commande.CommandText = "update seances set date_heure = @dateHeure where id_seance = @idSeance";
            commande.Parameters.AddWithValue("@dateHeure", dateHeure);
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                var seance = listeSeances.FirstOrDefault(a => a.IdSeance == idSeance);
                if (seance != null)
                {
                    seance.DateHeure = dateHeure;
                    seance.PlacesMax = placesMax;
                }
            }
        }

        //Suppression
        public async Task supprimerSeance(int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from seances where id_seance = @idSeance";
            commande.Parameters.AddWithValue("@idSeance", idSeance);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Seance seance = listeSeances.FirstOrDefault(c => c.IdSeance == idSeance);

                if (seance != null)
                {
                    listeSeances.Remove(seance);
                }
            }
        }
    }
}
