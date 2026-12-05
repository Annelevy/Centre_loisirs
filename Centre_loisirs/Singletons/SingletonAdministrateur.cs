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
    internal class SingletonAdministrateur
    {
        string connectionString;
        ObservableCollection<Administrateur> listeAdministrateurs;
        static SingletonAdministrateur instance = null;

        private SingletonAdministrateur()
        {
            connectionString = ConnexionBD.ConnectionString;
            listeAdministrateurs = new ObservableCollection<Administrateur>();
        }

        public static SingletonAdministrateur getInstance()
        {
            if (instance == null)
                instance = new SingletonAdministrateur();

            return instance;
        }

        public ObservableCollection<Administrateur> ListeAdministrateurs => listeAdministrateurs;

        public async Task<string> verifierAdmin(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select nom_utilisateur from administrateurs where nom_utilisateur = @nom and mot_de_passe = @mdp";
            commande.Parameters.AddWithValue("@nom", nomUtilisateur);
            commande.Parameters.AddWithValue("@mdp", motDePasse);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                return r.GetString("nom_utilisateur");
            }

            return null;
        }

        //Ajout
        public async Task ajouterAdministrateur(string nomUtilisateur, string mdp)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = @"
                insert into administrateurs (nom_utilisateur, mot_de_passe) 
                values (@nomUtilisateur, @mdp); select last_insert_id();";
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@mdp", mdp);

            await con.OpenAsync();
            int nouvelId = Convert.ToInt32(await commande.ExecuteScalarAsync());

            if (nouvelId > 0)
            {
                Administrateur administrateur = new Administrateur
                {
                    IdAdmin = nouvelId,
                    NomUtilisateur = nomUtilisateur,
                    MotDePasse = mdp
                };

                listeAdministrateurs.Add(administrateur);
            }
        }
    }
}
