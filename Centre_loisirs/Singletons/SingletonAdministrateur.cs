using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
            connectionString = ConnexionBD.ConnectionString;
        }

        public static SingletonAdministrateur getInstance()
        {
            if (instance == null)
                instance = new SingletonAdministrateur();

            return instance;
        }

        public async Task<string> verifierAdmin(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT nom_utilisateur FROM administrateurs WHERE nom_utilisateur = @nom AND mot_de_passe = @mdp";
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
    }
}
