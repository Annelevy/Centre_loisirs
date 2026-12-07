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
    internal class SingletonActivite
    {
        string connectionString;
        ObservableCollection<Activite> listeActivites;

        static SingletonActivite instance = null;

        private SingletonActivite()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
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
                select a.*, c.nom as nom_categorie,
                   ifnull((select avg(p.note_appreciation) 
                   from participations p 
                   inner join seances s on p.id_seance = s.id_seance 
                   where s.id_activite = a.id_activite 
                   and p.note_appreciation is not null), 0) as note_moyenne
                from activites a
                inner join categories c on a.id_categorie = c.id_categorie";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                Activite activite = new Activite
                {
                    IdActivite = r.GetInt32("id_activite"),
                    Nom = r.GetString("nom"),
                    IdCategorie = r.GetInt32("id_categorie"),
                    Categorie = r.GetString("nom_categorie"),
                    CoutOrganisation = r.GetDecimal("cout_organisation"),
                    PrixVente = r.GetDecimal("prix_vente"),
                    ImageUrl = r.GetString("image_url"),
                    NoteMoyenne = r.GetDecimal("note_moyenne")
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
                values (@nom, @idCategorie, @coutOrganisation, @prixVente, @imageURL);";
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

        //Modification
        public async Task modifierActivite(int idActivite, string nom, int idCategorie, decimal coutOrganisation, decimal prixVente, string imageURL)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                update activites set nom = @nom, id_categorie = @idCategorie,
                cout_organisation = @coutOrganisation, prix_vente = @prixVente, 
                image_url = @imageURL
                where id_activite = @idActivite";
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);
            commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", prixVente);
            commande.Parameters.AddWithValue("@imageURL", imageURL);

            await con.OpenAsync();
            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                var activite = listeActivites.FirstOrDefault(a => a.IdActivite == idActivite);
                if (activite != null)
                {
                    activite.Nom = nom;
                    activite.IdCategorie = idCategorie;
                    activite.CoutOrganisation = coutOrganisation;
                    activite.PrixVente = prixVente;
                    activite.ImageUrl = imageURL;
                }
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
