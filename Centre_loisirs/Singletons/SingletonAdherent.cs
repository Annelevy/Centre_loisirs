using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Centre_loisirs.Singletons
{
    internal class SingletonAdherent
    {
        string connectionString;
        static SingletonAdherent instance = null;

        private SingletonAdherent()
        {
            connectionString = ConnexionBD.ConnectionString;
        }

        public static SingletonAdherent getInstance()
        {
            if (instance == null)
                instance = new SingletonAdherent();

            return instance;
        }

        public async Task<bool> verifierAdherent(string numeroIdentification)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM adherents WHERE numero_identification = @numeroIdentification";
            commande.Parameters.AddWithValue("@numeroIdentification", numeroIdentification);

            await con.OpenAsync();
            var r = await commande.ExecuteScalarAsync();

            return Convert.ToInt32(r) > 0;
        }
    }
}
