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
    internal class SingletonActivite
    {
        string connectionString;
        ObservableCollection<Activite> listeActivites;

        static SingletonActivite instance = null;

        private SingletonActivite()
        {
            connectionString = ConnexionBD.ConnectionString;
            listeActivites = new ObservableCollection<Activite>();
        }

        public static SingletonActivite getInstance()
        {
            if (instance == null)
                instance = new SingletonActivite();

            return instance;
        }

        public ObservableCollection<Activite> ListeActivites => listeActivites;

        //Affichage
        public async Task chargerActivites() //charge la liste avec tous les activites
        {
            List<Activite> tempListe = new List<Activite>(); //Liste temporaire pour recueillir les données

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select a.*, c.nom as nom_categorie
                from activites a
                inner join categories c on a.id_categorie = c.id_categorie";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int idActivite = r.GetInt32("id_activite");
                string nom = r.GetString("nom");
                int idCategorie = r.GetInt32("id_categorie");
                decimal coutOrganisation = r.GetDecimal("cout_organisation");
                decimal prixVente = r.GetDecimal("prix_vente");
                string imageUrl = r.GetString("image_url");

                Activite activite = new Activite
                {
                    IdActivite = idActivite,
                    Nom = nom,
                    IdCategorie = idCategorie,
                    Categorie = r.GetString("nom_categorie"),
                    CoutOrganisation = coutOrganisation,
                    PrixVente = prixVente,
                    ImageUrl = imageUrl
                };

                tempListe.Add(activite);
            }

            listeActivites.Clear(); //permet de vider la liste avant de la recharger

            foreach (Activite activite in tempListe)
            {
                listeActivites.Add(activite);
            }
        }

        //Affichage dans la page d'ajout de séance
        public async Task<List<Activite>> getActivites()
        {
            List<Activite> liste = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                select a.id_activite, a.nom, c.nom as nom_categorie
                from activites a
                inner join categories c on a.id_categorie = c.id_categorie
                order by c.nom, a.nom";

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                liste.Add(new Activite
                {
                    IdActivite = r.GetInt32("id_activite"),
                    Nom = r.GetString("nom"),
                    Categorie = r.GetString("nom_categorie")
                });
            }
            return liste;
        }

        //Nb de séances
        public async Task<int> getNbSeances(int idActivite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select fn_nb_seances_activite(@idActivite)";
            commande.Parameters.AddWithValue("@idActivite", idActivite);

            await con.OpenAsync();
            var result = await commande.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        //Ajout
        public async Task ajouterActivite(string nom, int idCategorie, decimal coutOrganisation, decimal prixVente, string imageURL)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                insert into activites (nom, id_categorie, cout_organisation, prix_vente, image_url) 
                values (@nom, @idCategorie, @coutOrganisation, @prixVente, @imageURL);
                select last_insert_id();";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);
            commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", prixVente);
            commande.Parameters.AddWithValue("@imageURL", imageURL);

            await con.OpenAsync();
            int nouvelId = Convert.ToInt32(await commande.ExecuteScalarAsync());

            if (nouvelId > 0)
            {
                Activite activite = new Activite
                {
                    IdActivite = nouvelId,
                    Nom = nom,
                    IdCategorie = idCategorie,
                    CoutOrganisation = coutOrganisation,
                    PrixVente = prixVente,
                    ImageUrl = imageURL
                };

                listeActivites.Add(activite);
            }
        }

        //Suppression
        public async Task supprimerActivite(int idActivite)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "delete from activites where id_activite = @idActivite";
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Activite activite = listeActivites.FirstOrDefault(c => c.IdActivite == idActivite);

                if (activite != null)
                {
                    listeActivites.Remove(activite);
                }
            }
        }
    }
}
