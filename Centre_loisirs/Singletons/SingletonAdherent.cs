using Centre_loisirs.Classes;
using Centre_loisirs.NewFolder;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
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
            connectionString = ConfigurationBD.ChaineConnexion;
            listeAdherents = new ObservableCollection<Adherent>();
        }

        public static SingletonAdherent getInstance()
        {
            if (instance == null)
                instance = new SingletonAdherent();
            return instance;
        }

        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

     
        public async Task chargerAdherents()
        {
            List<Adherent> tempListe = new List<Adherent>(); // liste temporaire

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select * from adherents order by nom, prenom";

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                tempListe.Add(new Adherent
                {
                    NumeroIdentification = r.GetString("numero_identification"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r.GetInt32("age")
                });
            }

            listeAdherents.Clear(); 
            foreach (Adherent adherent in tempListe)
                listeAdherents.Add(adherent);
        }

       
        public async Task<Adherent> trouverAdherent(string numero)
        {
            Adherent adherent = null;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select * from adherents where numero_identification = @numero";
            commande.Parameters.AddWithValue("@numero", numero);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            if (await r.ReadAsync()) 
            {
                adherent = new Adherent
                {
                    NumeroIdentification = r.GetString("numero_identification"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r.GetInt32("age")
                };
            }
            return adherent;
        }

       
        public async Task<string> ajouterAdherent(string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            string numero = "";

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into adherents (nom, prenom, adresse, date_naissance) " +
                                   "values (@nom, @prenom, @adresse, @dateNaissance)";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                
                commande.CommandText = "select numero_identification from adherents " +
                                       "where nom = @nom and prenom = @prenom and date_naissance = @dateNaissance limit 1";
                var res = await commande.ExecuteScalarAsync();
                if (res is not null)
                    numero = res.ToString();

                await chargerAdherents();
            }
            return numero;
        }

        
        public async Task modifierAdherent(string numero, string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update adherents set nom = @nom, prenom = @prenom, adresse = @adresse, " +
                                   "date_naissance = @dateNaissance, " +
                                   "age = timestampdiff(year, @dateNaissance, curdate()) " +
                                   "where numero_identification = @numero";
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
                await chargerAdherents(); 
        }

        
        public async Task supprimerAdherent(string numero)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            await con.OpenAsync();

            commande.CommandText = "delete from participations where numero_identification = @numero";
            commande.Parameters.AddWithValue("@numero", numero);
            await commande.ExecuteNonQueryAsync();

            commande.CommandText = "delete from adherents where numero_identification = @numero";
            int i = await commande.ExecuteNonQueryAsync();
            if (i > 0)
            {
                Adherent adherent = listeAdherents.FirstOrDefault(a => a.NumeroIdentification == numero);
                if (adherent != null)
                    listeAdherents.Remove(adherent);
            }
        }
    }
}

