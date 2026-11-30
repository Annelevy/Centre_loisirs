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
            connectionString = ConnexionBD.ConnectionString;
        }

        public static SingletonAdministrateur getInstance()
        {
            if (instance == null)
                instance = new SingletonAdministrateur();

            return instance;
        }

        public async Task<bool> verifierAdmin(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM administrateurs WHERE nom_utilisateur = @nom AND mot_de_passe = @mdp";
            commande.Parameters.AddWithValue("@nom", nomUtilisateur);
            commande.Parameters.AddWithValue("@mdp", motDePasse);

            await con.OpenAsync();
            var r = await commande.ExecuteScalarAsync();

            return Convert.ToInt32(r) > 0;
        }
    }
}
