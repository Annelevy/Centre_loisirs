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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs.Pages.Categories
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageCategories : Page
    {
        public PageCategories()
        {
            InitializeComponent();
            gvCategories.ItemsSource = SingletonCategorie.getInstance().ListeCategories;
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonCategorie.getInstance().chargerCategories();
            }
            catch (MySqlException ex)
            {
                ContentDialog dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Erreur",
                    Content = ex.Message,
                    CloseButtonText = "OK"
                };
                await dialog.ShowAsync();
            }
            finally
            {
                prRing.Visibility = Visibility.Collapsed;
                prRing.IsActive = false;
            }
        }

        private void btnAjouterCategorie_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageAjoutCategorie));
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Categorie categorie)
            {
                Frame.Navigate(typeof(PageModifierCategorie), categorie);
            }
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Categorie categorie = bouton.DataContext as Categorie;

            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = this.XamlRoot;
            dialog.Title = "Suppression de catégorie";
            dialog.PrimaryButtonText = "Oui";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Primary;
            dialog.Content = $"Voulez-vous supprimer la catégorie {categorie.Nom} ?";

            ContentDialogResult resultat = await dialog.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                await SingletonCategorie.getInstance().supprimerCategorie(categorie.IdCategorie);
                //ptit message de succès
                infoBarSucces.Message = $"{categorie.Nom} supprimé avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
            }
        }
    }
}
