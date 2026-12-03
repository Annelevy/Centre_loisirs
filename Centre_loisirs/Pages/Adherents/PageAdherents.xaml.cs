using Centre_loisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAdherents : Page
    {
        public PageAdherents()
        {
            InitializeComponent();
            afficherControlesAdmin();
            cacherControlesAdmin();
            gvAdherents.ItemsSource = SingletonAdherent.getInstance().ListeAdherents;
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonAdherent.getInstance().chargerAdherents();
            }
            catch (MySqlException ex)
            {
                //message d'erreur eventuel
            }
            finally
            {
                prRing.Visibility = Visibility.Collapsed;
                prRing.IsActive = false;
            }
        }

        private void btnExporterAdherents_Click(object sender, RoutedEventArgs e)
        {
            exporterCSV();
        }

        private async Task exporterCSV()
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "liste_adherents";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();

            if (monFichier != null)
            {
                var liste = SingletonAdherent.getInstance().ListeAdherents;

                var lignes = new List<string>
                {
                    "NumeroIdentification;Nom;Prenom;Adresse;DateNaissance;Age"
                };

                foreach (var adherent in liste)
                {
                    lignes.Add($"{adherent.NumeroIdentification};{adherent.Nom};{adherent.Prenom};{adherent.Adresse};{adherent.DateNaissance};{adherent.Age}");
                }

                await Windows.Storage.FileIO.WriteLinesAsync(monFichier, lignes, Windows.Storage.Streams.UnicodeEncoding.Utf8);
            }
        }

        private void gvAdherents_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (SessionUtilisateur.EstAdmin)
            {
                var adherent = e.ClickedItem as Adherent;
                if (adherent != null)
                {
                    Frame.Navigate(typeof(PageDetailsAdherent), adherent);
                }
            }
        }

        //Vsibilité des contrôles
        private void afficherControlesAdmin()
        {
            if (SessionUtilisateur.EstAdmin)
            {
                btnExporterAdherents.Visibility = Visibility.Visible;
            }
        }

        private void cacherControlesAdmin()
        {
            if (!SessionUtilisateur.EstAdmin)
            {
                btnExporterAdherents.Visibility = Visibility.Collapsed;
            }
        }
    }
}
