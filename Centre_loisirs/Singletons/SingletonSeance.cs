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
    internal class SingletonSeance
    {
        string connectionString;

        static SingletonSeance instance = null;

        private SingletonSeance()
        {
            connectionString = ConnexionBD.ConnectionString;
        }

        public static SingletonSeance getInstance()
        {
            if (instance == null)
                instance = new SingletonSeance();

            return instance;
        }

        public async Task<List<Seance>> getSeancesParActivite(int idActivite)
        {
            List<Seance> liste = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from seances Where id_activite = @id";
            commande.Parameters.AddWithValue("@id", idActivite);

            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Seance seance = new Seance
                {
                    IdSeance = r.GetInt32("id_seance"),
                    IdActivite = r.GetInt32("id_activite"),
                    DateHeure = r.GetDateTime("date_heure"),
                    PlacesDisponibles = r.GetInt32("places_disponibles"),
                    PlacesMax = r.GetInt32("places_max")
                };
                liste.Add(seance);
            }

            return liste;
        }
    }
}
