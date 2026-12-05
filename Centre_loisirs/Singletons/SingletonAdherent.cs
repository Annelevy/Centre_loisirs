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
    internal class SingletonAdherent
    {
        string connectionString;
        ObservableCollection<Adherent> listeAdherents;

        static SingletonAdherent instance = null;

        private SingletonAdherent()
        {
            connectionString = ConnexionBD.ConnectionString;
            listeAdherents = new ObservableCollection<Adherent>();
        }

        public static SingletonAdherent getInstance()
        {
            if (instance == null)
                instance = new SingletonAdherent();

            return instance;
        }

        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

        public async Task<string> verifierAdherent(string numeroIdentification)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select prenom, nom from adherents where numero_identification = @numeroIdentification";
            commande.Parameters.AddWithValue("@numeroIdentification", numeroIdentification);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                string prenom = r.GetString("prenom");
                string nom = r.GetString("nom");
                return $"{prenom} {nom}";
            }

            return null;
        }

        //Affichage
        public async Task chargerAdherents() //charge la liste avec tous les adherents
        {
            List<Adherent> tempListe = new List<Adherent>(); //Liste temporaire pour recueillir les données

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from adherents";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                string numeroIdentification = r.GetString("numero_identification");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                DateTime dateNaissance = r.GetDateTime("date_naissance");
                int age = r.GetInt32("age");

                Adherent adherent = new Adherent
                {
                    NumeroIdentification = numeroIdentification,
                    Nom = nom,
                    Prenom = prenom,
                    Adresse = adresse,
                    DateNaissance = dateNaissance,
                    Age = age
                };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear(); //permet de vider la liste avant de la recharger

            foreach (Adherent adherent in tempListe)
            {
                listeAdherents.Add(adherent);
            }
        }

        //Affichage activités d'un adherent
        public async Task<List<Activite>> getActivitesParAdherent(string numeroIdentification)
        {
            List<Activite> liste = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select distinct a.id_activite, a.nom, a.image_url, c.nom as nom_categorie
                From participations p
                inner join seances s on p.id_seance = s.id_seance
                inner join activites a on s.id_activite = a.id_activite
                inner join categories c on a.id_categorie = c.id_categorie
                where p.numero_identification = @numero";
            commande.Parameters.AddWithValue("@numero", numeroIdentification);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Activite
                {
                    IdActivite = r.GetInt32("id_activite"),
                    Nom = r.GetString("nom"),
                    ImageUrl = r.GetString("image_url"),
                    Categorie = r.GetString("nom_categorie")
                });
            }

            return liste;
        }

        //Nb de participations
        public async Task<int> getNbParticipations(string numIdentification)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select fn_nb_participations_adherent(@numIdentification)";
            commande.Parameters.AddWithValue("@numIdentification", numIdentification);

            await con.OpenAsync();
            var result = await commande.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        //Ajout
        public async Task ajouterAdherent(string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                insert into adherents (nom, prenom, adresse, date_naissance) 
                values (@nom, @prenom, @adresse, @dateNaissance)";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                // Recharge la liste pour avoir le numéro généré par le trigger
                await chargerAdherents();
            }
        }

        //Suppression
        public async Task supprimerAdherent(string idAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from adherents where numero_identification = @idAdherent";
            commande.Parameters.AddWithValue("@idAdherent", idAdherent);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Adherent adherent = listeAdherents.FirstOrDefault(c => c.NumeroIdentification == idAdherent);

                if (adherent != null)
                {
                    listeAdherents.Remove(adherent);
                }
            }
        }
    }
}
