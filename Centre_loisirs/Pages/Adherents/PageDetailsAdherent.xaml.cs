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
    public sealed partial class PageDetailsAdherent : Page
    {
        private Adherent adherentCourant;
        private ObservableCollection<Activite> listeActivites = new ObservableCollection<Activite>();

        public PageDetailsAdherent()
        {
            InitializeComponent();
            gvActivitesParticipees.ItemsSource = listeActivites;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Adherent adherent)
            {
                adherentCourant = adherent;
                afficherInfosAdherent();
                chargerActivites();
            }
        }

        private void afficherInfosAdherent()
        {
            if (adherentCourant == null) return;

            txtNumero.Text = adherentCourant.NumeroIdentification;
            txtNomComplet.Text = adherentCourant.NomComplet;
            txtAdresse.Text = $"Adresse : {adherentCourant.Adresse}";
            txtDateNaissance.Text = $"Date de naissance : {adherentCourant.DateNaissanceFormatee}";
            txtAge.Text = $"Age : {adherentCourant.AgeAffiche}";
        }

        private async Task chargerActivites()
        {
            if (adherentCourant == null) return;

            listeActivites.Clear();

            //récupérer les activités de cet adherent
            var activites = await SingletonAdherent.getInstance().getActivitesParAdherent(adherentCourant.NumeroIdentification);
            int nb = await SingletonAdherent.getInstance().getNbParticipations(adherentCourant.NumeroIdentification);
            txtNbParticipations.Text = $"({nb} participation(s))";

            foreach (var activite in activites)
            {
                listeActivites.Add(activite);
            }
        }

        ///////////////////a faire
        ///////////////////
        ///////////////////
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageModifierAdherent));
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (adherentCourant == null) return;

            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = this.XamlRoot;
            dialog.Title = "Suppression d'adhérent";
            dialog.PrimaryButtonText = "Oui";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Primary;
            dialog.Content = $"Voulez-vous supprimer {adherentCourant.NomComplet} ({adherentCourant.NumeroIdentification}) ?";

            ContentDialogResult resultat = await dialog.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                await SingletonAdherent.getInstance().supprimerAdherent(adherentCourant.NumeroIdentification);
                //ptit message de succès
                infoBarSucces.Message = $"{adherentCourant.NomComplet} supprimé avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.GoBack();
            }
        }
    }
}
