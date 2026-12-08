using Centre_loisirs.Classes;
using Centre_loisirs.Singletons;
using Centre_loisirs.Utilitaires;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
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

namespace Centre_loisirs.Pages.Inscriptions
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageInscriptionActivite : Page
    {
        ObservableCollection<Seance> listeSeances = SingletonParticipation.getInstance().ListeSeancesActivite;

        
        Activite activite = null;

        public PageInscriptionActivite()
        {
            InitializeComponent();
        }

       
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Activite activiteRecue)
            {
                activite = activiteRecue;
                tblNomActivite.Text = activite.Nom;
                tblCategorie.Text = activite.Categorie;
                tblNoteMoyenne.Text = activite.NoteMoyenneAffiche;
                tblPrix.Text = $"{activite.PrixVente:0.00} $ par personne";

                if (Uri.IsWellFormedUriString(activite.ImageUrl, UriKind.Absolute))
                    imgActivite.Source = new BitmapImage(new Uri(activite.ImageUrl));

               
                bool estAdherent = SessionUtilisateur.EstAdherent;
                tblMessageConnexion.Visibility = estAdherent ? Visibility.Collapsed : Visibility.Visible;
                lvSeances.IsEnabled = estAdherent;

                await chargerSeances();
            }
            else if (this.Frame.CanGoBack)
            {
                
                this.Frame.GoBack();
            }
        }

        private async Task afficherMessage(string titre, string message)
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

       
        private string numeroAdherentConnecte()
        {
            return SessionUtilisateur.EstAdherent ? SessionUtilisateur.AdherentConnecte.NumeroIdentification : "";
        }

       
        private async Task chargerSeances()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;
            try
            {
                await SingletonParticipation.getInstance().chargerSeancesActivite(activite.IdActivite, numeroAdherentConnecte());

                tblAucuneSeance.Visibility = listeSeances.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

                await mettreAJourNote();
            }
            catch (MySqlException ex)
            {
                await afficherMessage("Erreur", "Impossible de charger les séances : " + ex.Message);
            }
            finally
            {
                prRing.IsActive = false;
                prRing.Visibility = Visibility.Collapsed;
            }
        }

        
        private async Task mettreAJourNote()
        {
            panelNote.Visibility = Visibility.Collapsed;

            if (!SessionUtilisateur.EstAdherent)
                return;

            bool estInscrit = listeSeances.Any(s => s.EstInscrit);
            if (!estInscrit)
                return;

            int note = await SingletonParticipation.getInstance().obtenirNoteAdherent(numeroAdherentConnecte(), activite.IdActivite);

            panelNote.Visibility = Visibility.Visible;
            if (note > 0)
            {
               
                panelSaisieNote.Visibility = Visibility.Collapsed;
                tblNoteActuelle.Text = $"Votre note : {note} / 5";
                tblNoteActuelle.Visibility = Visibility.Visible;
            }
            else
            {
                panelSaisieNote.Visibility = Visibility.Visible;
                tblNoteActuelle.Visibility = Visibility.Collapsed;
            }
        }

       
        private async void btnInscrire_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;                
            Seance seance = button.DataContext as Seance;    
            if (seance == null || !SessionUtilisateur.EstAdherent)
                return;

            try
            {
                await SingletonParticipation.getInstance().inscrireAdherent(numeroAdherentConnecte(), seance.IdSeance);
                await afficherMessage("Inscription réussie", $"Vous êtes inscrit(e) à la séance du {seance.DateHeureFormatee}.");
                await chargerSeances();
            }
            catch (MySqlException ex)
            {
                
                await afficherMessage("Inscription impossible", ex.Message);
            }
        }

        
        private async void btnDesinscrire_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Seance seance = button.DataContext as Seance;
            if (seance == null || !SessionUtilisateur.EstAdherent)
                return;

            ContentDialog dialogConfirmation = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Se désinscrire",
                Content = $"Voulez-vous vraiment annuler votre inscription à la séance du {seance.DateHeureFormatee} ?",
                PrimaryButtonText = "Se désinscrire",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            if (await dialogConfirmation.ShowAsync() == ContentDialogResult.Primary)
            {
                try
                {
                    await SingletonParticipation.getInstance().annulerInscription(numeroAdherentConnecte(), seance.IdSeance);
                    await afficherMessage("Désinscription réussie", "Votre inscription a été annulée.");
                    await chargerSeances();
                }
                catch (MySqlException ex)
                {
                    await afficherMessage("Désinscription impossible", ex.Message);
                }
            }
        }

        
        private async void btnNoter_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionUtilisateur.EstAdherent)
                return;

            int note = (int)sldNote.Value;

            try
            {
                await SingletonParticipation.getInstance().noterActivite(numeroAdherentConnecte(), activite.IdActivite, note);
                await afficherMessage("Merci !", $"Votre note de {note} / 5 a été enregistrée.");
                await mettreAJourNote();
            }
            catch (MySqlException ex)
            {
                await afficherMessage("Note impossible", ex.Message);
            }
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame.CanGoBack)
                this.Frame.GoBack();
        }
    }
}
