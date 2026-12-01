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
    }
}
