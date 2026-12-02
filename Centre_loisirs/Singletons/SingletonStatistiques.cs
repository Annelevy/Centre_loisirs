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
    internal class SingletonStatistiques
    {
        string connectionString;

        static SingletonStatistiques instance = null;

        private SingletonStatistiques()
        {
            connectionString = ConnexionBD.ConnectionString;
        }

        public static SingletonStatistiques getInstance()
        {
            if (instance == null)
                instance = new SingletonStatistiques();

            return instance;
        }

        public async Task<string> getParticipantPlusSeances()
        {
            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_participant_plus_seances", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                string nom = r.GetString("nom_complet");
                string numero = r.GetString("numero_identification");
                int nb = r.GetInt32("nb_seances");
                return $"{nom} ({numero}) — {nb} séances";
            }
            return "Aucune donnée";
        }

        public async Task<List<string>> getPrixMoyenParParticipant()
        {
            List<string> liste = new List<string>();
            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_prix_moyen_par_participant", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string nom = r.GetString("nom_complet");
                decimal prix = r.GetDecimal("prix_moyen");
                liste.Add($"{nom} : {prix:C}");
            }
            return liste;
        }

        public async Task<List<string>> getNotesParActivite()
        {
            List<string> liste = new List<string>();
            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_notes_par_activite order by activite", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string activite = r.GetString("activite");
                string participant = r.GetString("participant");
                int note = r.GetInt32("note_appreciation");
                liste.Add($"{activite} — {participant} : {note}/5");
            }
            return liste;
        }

        public async Task<List<string>> getMoyenneNotes()
        {
            List<string> liste = new List<string>();
            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_moyenne_notes_activites order by activite", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string activite = r.GetString("activite");
                decimal moyenne = r.GetDecimal("moyenne");
                liste.Add($"{activite} : {moyenne:0.00}/5");
            }
            return liste;
        }

        public async Task<List<string>> getParticipantsParActivite()
        {
            List<string> liste = new List<string>();
            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_nb_participants_par_activite order by activite", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string activite = r.GetString("activite");
                int nb = r.GetInt32("nb_participants");
                liste.Add($"{activite} : {nb} participant(s)");
            }
            return liste;
        }

        public async Task<List<string>> getParticipantsParMois()
        {
            List<string> liste = new List<string>();
            string[] nomMois = {
                "", "Janvier", "Février", "Mars", "Avril", "Mai", "Juin",
                "Juillet", "Août", "Septembre", "Octobre", "Novembre", "Décembre"
            };

            using var con = new MySqlConnection(connectionString);
            using var commande = new MySqlCommand("select * from vue_participants_moyen_par_mois", con);
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                int mois = r.GetInt32("mois");
                decimal moyenne = r.GetDecimal("moyenne_participants");
                string moisAffiche = nomMois[mois];
                liste.Add($"{moisAffiche} : {moyenne:0.00} participant(s)");
            }
            return liste;
        }
    }
}
