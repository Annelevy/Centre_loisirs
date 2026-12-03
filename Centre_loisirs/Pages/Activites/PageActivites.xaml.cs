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
    public sealed partial class PageActivites : Page
    {
        public PageActivites()
        {
            InitializeComponent();
            afficherControlesAdmin();
            cacherControlesAdmin();
            gvActivites.ItemsSource = SingletonActivite.getInstance().ListeActivites;
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonActivite.getInstance().chargerActivites();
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

        private void btnExporterActivites_Click(object sender, RoutedEventArgs e)
        {
            exporterCSV();
        }

        private async Task exporterCSV()
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "liste_activites";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();

            if (monFichier != null)
            {
                var liste = SingletonActivite.getInstance().ListeActivites;

                var lignes = new List<string>
                {
                    "IdActivite;Nom;Categorie;CoutOrganisation;PrixVente;ImageUrl"
                };

                foreach (var activite in liste)
                {
                    lignes.Add($"{activite.IdActivite};{activite.Nom};{activite.Categorie};{activite.CoutOrganisation};{activite.PrixVente};{activite.ImageUrl}");
                }

                await Windows.Storage.FileIO.WriteLinesAsync(monFichier, lignes, Windows.Storage.Streams.UnicodeEncoding.Utf8);
            }
        }

        private void gvActivites_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Activite activite)
            {
                Frame.Navigate(typeof(PageDetailsActivite), activite);
            }
        }

        //Vsibilité des contrôles
        private void afficherControlesAdmin()
        {
            if (SessionUtilisateur.EstAdmin)
            {
                btnExporterActivites.Visibility = Visibility.Visible;
            }
        }

        private void cacherControlesAdmin()
        {
            if (!SessionUtilisateur.EstAdmin)
            {
                btnExporterActivites.Visibility = Visibility.Collapsed;
            }
        }
    }
}
