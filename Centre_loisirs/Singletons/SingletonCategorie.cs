using Centre_loisirs.Classes;
using Centre_loisirs.NewFolder;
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
    internal class SingletonCategorie
    {
        string connectionString;
        ObservableCollection<Categorie> listeCategories;

        static SingletonCategorie instance = null;

        private SingletonCategorie()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
            listeCategories = new ObservableCollection<Categorie>();
        }

        public static SingletonCategorie getInstance()
        {
            if (instance == null)
                instance = new SingletonCategorie();

            return instance;
        }

        public ObservableCollection<Categorie> ListeCategories => listeCategories;

        //Affichage
        public async Task chargerCategories() //charge la liste avec tous les activites
        {
            List<Categorie> tempListe = new List<Categorie>(); //Liste temporaire pour recueillir les données

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select * from categories";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int idCategorie = r.GetInt32("id_categorie");
                string nom = r.GetString("nom");

                Categorie categorie = new Categorie
                {
                    IdCategorie = idCategorie,
                    Nom = nom
                };

                tempListe.Add(categorie);
            }

            listeCategories.Clear(); //permet de vider la liste avant de la recharger

            foreach (Categorie categorie in tempListe)
            {
                listeCategories.Add(categorie);
            }
        }

        //Affichage dans la page d'ajout d'activité
        public async Task<List<Categorie>> getCategories()
        {
            List<Categorie> liste = new List<Categorie>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select id_categorie, nom from categories";

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Categorie
                {
                    IdCategorie = r.GetInt32("id_categorie"),
                    Nom = r.GetString("nom")
                });
            }
            return liste;
        }

        //Ajout
        public async Task ajouterCategorie(string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into categories (nom) values (@nom); select last_insert_id();";
            commande.Parameters.AddWithValue("@nom", nom);

            await con.OpenAsync();
            int nouvelId = Convert.ToInt32(await commande.ExecuteScalarAsync());

            if (nouvelId > 0)
            {
                Categorie categorie = new Categorie
                {
                    IdCategorie = nouvelId,
                    Nom = nom
                };

                listeCategories.Add(categorie);
            }
        }

        //Modification
        public async Task modifierCategorie(int idCategorie, string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "update categories set nom = @nom where id_categorie = @idCategorie";
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);
            commande.Parameters.AddWithValue("@nom", nom);

            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                var categorie = listeCategories.FirstOrDefault(a => a.IdCategorie == idCategorie);
                if (categorie != null) categorie.Nom = nom;
            }
        }

        //Suppression
        public async Task supprimerCategorie(int idCategorie)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from categories where id_categorie = @idCategorie";
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Categorie categorie = listeCategories.FirstOrDefault(c => c.IdCategorie == idCategorie);

                if (categorie != null)
                {
                    listeCategories.Remove(categorie);
                }
            }
        }
    }
}
