using Centre_loisirs.Classes;
using Centre_loisirs.Singletons;
using Centre_loisirs.Utilitaires;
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
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs.Pages.Adherents
{
    public sealed partial class PageAdherents : Page
    {
        
        ObservableCollection<Adherent> listeAdherents = SingletonAdherent.getInstance().ListeAdherents;

        public PageAdherents()
        {
            InitializeComponent();
        }

       
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;
            try
            {
                await SingletonAdherent.getInstance().chargerAdherents();
            }
            catch (MySqlException ex)
            {
                ContentDialog dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Erreur",
                    Content = "Impossible de charger les adhérents : " + ex.Message,
                    CloseButtonText = "OK"
                };
                await dialog.ShowAsync();
            }
            finally
            {
                prRing.IsActive = false;
                prRing.Visibility = Visibility.Collapsed;
            }
        }

        private void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            
            this.Frame.Navigate(typeof(PageAjoutAdherent));
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;                   
            Adherent adherent = button.DataContext as Adherent; 
            if (adherent != null)
            {
               
                this.Frame.Navigate(typeof(PageDetailsAdherent), adherent);
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Adherent adherent = button.DataContext as Adherent;
            if (adherent != null)
            {
                this.Frame.Navigate(typeof(PageModificationAdherent), adherent);
            }
        }

       
        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Adherent adherent = button.DataContext as Adherent;
            if (adherent == null)
                return;

            ContentDialog dialogConfirmation = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Supprimer un adhérent",
                Content = $"Voulez-vous vraiment supprimer {adherent.Prenom} {adherent.Nom} ? " +
                          "Ses inscriptions aux séances seront aussi supprimées.",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            if (await dialogConfirmation.ShowAsync() == ContentDialogResult.Primary)
            {
                try
                {
                    await SingletonAdherent.getInstance().supprimerAdherent(adherent.NumeroIdentification);

                    ContentDialog dialogSucces = new ContentDialog
                    {
                        XamlRoot = this.XamlRoot,
                        Title = "Suppression réussie",
                        Content = "L'adhérent a été supprimé.",
                        CloseButtonText = "OK"
                    };
                    await dialogSucces.ShowAsync();
                }
                catch (MySqlException ex)
                {
                    ContentDialog dialogErreur = new ContentDialog
                    {
                        XamlRoot = this.XamlRoot,
                        Title = "Erreur",
                        Content = "La suppression a échoué : " + ex.Message,
                        CloseButtonText = "OK"
                    };
                    await dialogErreur.ShowAsync();
                }
            }
        }

        private async void btnExporter_Click(object sender, RoutedEventArgs e)
        {
            if (listeAdherents.Count == 0)
            {
                await afficherMessageExport("Exportation", "Il n'y a aucun adhérent à exporter.");
                return;
            }

            var picker = new Windows.Storage.Pickers.FileSavePicker();
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);
            picker.SuggestedFileName = "adherents";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile monFichier = await picker.PickSaveFileAsync();
            if (monFichier != null) 
            {
                try
                {
                    List<string> lignes = new List<string>();
                    lignes.Add("numero_identification;nom;prenom;adresse;date_naissance;age");

                    foreach (Adherent a in listeAdherents)
                    {
                        string adresse = a.Adresse.Replace(";", ",");
                        lignes.Add($"{a.NumeroIdentification};{a.Nom};{a.Prenom};{adresse};{a.DateNaissance.ToString("yyyy-MM-dd")};{a.Age}");
                    }

                    await Windows.Storage.FileIO.WriteLinesAsync(monFichier, lignes,
                        Windows.Storage.Streams.UnicodeEncoding.Utf8);

                    await afficherMessageExport("Exportation réussie", "La liste des adhérents a été exportée.");
                }
                catch (Exception)
                {
                    await afficherMessageExport("Erreur", "Impossible d'écrire le fichier. Vérifiez qu'il n'est pas ouvert dans un autre programme.");
                }
            }
        }

        private async Task afficherMessageExport(string titre, string message)
        {
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = titre,
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }
    }
}