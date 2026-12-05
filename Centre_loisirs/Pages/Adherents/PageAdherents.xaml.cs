using Centre_loisirs.Classes;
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
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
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
            // À activer quand PageAjoutAdherent existera :
            // this.Frame.Navigate(typeof(PageAjoutAdherent));
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;                   
            Adherent adherent = button.DataContext as Adherent; 
            if (adherent != null)
            {
                // À activer quand PageDetailsAdherent existera :
                // this.Frame.Navigate(typeof(PageDetailsAdherent), adherent);
            }
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Adherent adherent = button.DataContext as Adherent;
            if (adherent != null)
            {
                // À activer quand PageModificationAdherent existera :
                // this.Frame.Navigate(typeof(PageModificationAdherent), adherent);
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

        // Export CSV : à faire plus tard
        private void btnExporter_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}