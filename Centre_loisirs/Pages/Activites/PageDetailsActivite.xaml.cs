using Centre_loisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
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

namespace Centre_loisirs
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageDetailsActivite : Page
    {
        private Activite activiteCourante;
        private ObservableCollection<Seance> listeSeances = new ObservableCollection<Seance>();

        public PageDetailsActivite()
        {
            InitializeComponent();
            afficherControlesAdmin();
            cacherControlesAdmin();
            gvSeances.ItemsSource = listeSeances;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Activite activite)
            {
                activiteCourante = activite;
                afficherInfosActivite();
                chargerSeances();
            }
        }

        private void afficherInfosActivite()
        {
            if (activiteCourante == null) return;

            imgActivite.Source = new BitmapImage(new Uri(activiteCourante.ImageUrl));
            txtNom.Text = activiteCourante.Nom;
            txtCategorie.Text = activiteCourante.Categorie;
            txtCoutOrganisation.Text = $"Coût d'organisation : {activiteCourante.CoutOrganisation:C}";
            txtPrixVente.Text = $"Prix de vente : {activiteCourante.PrixVente:C}";
        }

        private async Task chargerSeances()
        {
            if (activiteCourante == null) return;

            listeSeances.Clear();

            //récupérer les séances de cette activité
            var seances = await SingletonSeance.getInstance().getSeancesParActivite(activiteCourante.IdActivite);
            int nb = await SingletonActivite.getInstance().getNbSeances(activiteCourante.IdActivite);
            txtNbSeances.Text = $"({nb} séance(s))";

            foreach (var seance in seances)
            {
                listeSeances.Add(seance);
            }
        }

        private void gvSeances_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is Seance seance)
            {
                Frame.Navigate(typeof(PageDetailsSeance), seance.IdSeance);
            }
        }

        ///////////////////a faire
        ///////////////////
        ///////////////////
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageModifierActivite));
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (activiteCourante == null) return;

            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = this.XamlRoot;
            dialog.Title = "Suppression d'activité";
            dialog.PrimaryButtonText = "Oui";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Primary;
            dialog.Content = $"Voulez-vous supprimer l'activité {activiteCourante.Nom} ?";

            ContentDialogResult resultat = await dialog.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                await SingletonActivite.getInstance().supprimerActivite(activiteCourante.IdActivite);
                //ptit message de succès
                infoBarSucces.Message = $"{activiteCourante.Nom} supprimée avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.GoBack();
            }
        }

        //Vsibilité des contrôles
        private void afficherControlesAdmin()
        {
            if (SessionUtilisateur.EstAdmin)
            {
                btnModifier.Visibility = Visibility.Visible;
                btnSupprimer.Visibility = Visibility.Visible;
            }
        }

        private void cacherControlesAdmin()
        {
            if (!SessionUtilisateur.EstAdmin)
            {
                btnModifier.Visibility = Visibility.Collapsed;
                btnSupprimer.Visibility = Visibility.Collapsed;
            }
        }
    }
}
