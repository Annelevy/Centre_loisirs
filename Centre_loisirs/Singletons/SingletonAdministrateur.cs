using Centre_loisirs.NewFolder;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Singletons
{
    internal class SingletonAdministrateur
    {
        string connectionString;
        static SingletonAdministrateur instance = null;

        private SingletonAdministrateur()
        {
            connectionString = ConfigurationBD.ChaineConnexion;
        }

        public static SingletonAdministrateur getInstance()
        {
            if (instance == null)
                instance = new SingletonAdministrateur();
            return instance;
        }

       
        public async Task<bool> verifierAdministrateur(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "select count(*) from administrateurs " +
                                   "where nom_utilisateur = @nomUtilisateur and binary mot_de_passe = @motDePasse";
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            await con.OpenAsync();
            var res = await commande.ExecuteScalarAsync();
            return res is not null && Convert.ToInt32(res) > 0;
        }


        public async Task ajouterAdministrateur(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "insert into administrateurs (nom_utilisateur, mot_de_passe) " +
                                   "values (@nomUtilisateur, @motDePasse)";
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();
        }
    }
}
