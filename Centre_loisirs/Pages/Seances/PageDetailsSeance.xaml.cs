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

namespace Centre_loisirs.Pages.Seances
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageDetailsSeance : Page
    {
        private Seance seanceCourante;
        private ObservableCollection<Adherent> listeParticipants = new ObservableCollection<Adherent>();

        public PageDetailsSeance()
        {
            InitializeComponent();
            afficherControlesAdmin();
            cacherControlesAdmin();
            gvParticipants.ItemsSource = listeParticipants;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int idSeance)
            {
                chargerSeance(idSeance);
            }
        }

        private async Task chargerSeance(int idSeance)
        {
            seanceCourante = await SingletonSeance.getInstance().getSeance(idSeance);
            if (seanceCourante == null) return;

            txtActivite.Text = seanceCourante.NomActivite;
            txtDateHeure.Text = seanceCourante.DateHeure.ToString("dd/MM/yyyy HH:mm");
            txtPlacesDisponibles.Text = $"Places disponibles : {seanceCourante.PlacesDisponibles}/{seanceCourante.PlacesMax}";

            listeParticipants.Clear();
            var participants = await SingletonSeance.getInstance().getParticipantsSeance(idSeance);
            foreach (var p in participants)
                listeParticipants.Add(p);
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageModifierSeance), seanceCourante);
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (seanceCourante == null) return;

            ContentDialog dialog = new ContentDialog();
            dialog.XamlRoot = this.XamlRoot;
            dialog.Title = "Suppression de séance";
            dialog.PrimaryButtonText = "Oui";
            dialog.CloseButtonText = "Annuler";
            dialog.DefaultButton = ContentDialogButton.Primary;
            dialog.Content = $"Voulez-vous supprimer la séance {seanceCourante.IdSeance} du {seanceCourante.DateHeureFormatee} ?";

            ContentDialogResult resultat = await dialog.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                await SingletonSeance.getInstance().supprimerSeance(seanceCourante.IdSeance);
                //ptit message de succès
                infoBarSucces.Message = $"Séance {seanceCourante.IdSeance} supprimée avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.GoBack();
            }
        }

        //Vsibilité des contrôles
        private void afficherControlesAdmin()
        {
            if (SessionUtilisateur.EstAdministrateur)
            {
                btnModifier.Visibility = Visibility.Visible;
                btnSupprimer.Visibility = Visibility.Visible;
            }
        }

        private void cacherControlesAdmin()
        {
            if (!SessionUtilisateur.EstAdministrateur)
            {
                btnModifier.Visibility = Visibility.Collapsed;
                btnSupprimer.Visibility = Visibility.Collapsed;
            }
        }
    }
}
