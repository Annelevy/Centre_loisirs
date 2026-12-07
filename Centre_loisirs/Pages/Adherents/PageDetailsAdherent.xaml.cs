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
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageDetailsAdherent : Page
    {
        ObservableCollection<Participation> listeParticipations = SingletonParticipation.getInstance().ListeParticipations;
        public PageDetailsAdherent()
        {
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Adherent adherent)
            {
                tblNomComplet.Text = $"{adherent.Prenom} {adherent.Nom}";
                tblNumero.Text = adherent.NumeroIdentification;
                tblDateNaissance.Text = adherent.DateNaissanceTexte;
                tblAge.Text = $"{adherent.Age} ans";
                tblAdresse.Text = adherent.Adresse;

                listeParticipations.Clear(); 
                tblNbActivites.Text = "";
                tblAucuneActivite.Visibility = Visibility.Collapsed;

                prRing.Visibility = Visibility.Visible;
                prRing.IsActive = true;
                try
                {
                    await SingletonParticipation.getInstance().chargerParticipationsAdherent(adherent.NumeroIdentification);

                    tblNbActivites.Text = $"({listeParticipations.Count})";
                    if (listeParticipations.Count == 0)
                        tblAucuneActivite.Visibility = Visibility.Visible;
                }
                catch (MySqlException ex)
                {
                    ContentDialog dialog = new ContentDialog
                    {
                        XamlRoot = this.XamlRoot,
                        Title = "Erreur",
                        Content = "Impossible de charger les activités de l'adhérent : " + ex.Message,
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
            else if (this.Frame.CanGoBack)
            {
                
                this.Frame.GoBack();
            }
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame.CanGoBack)
                this.Frame.GoBack();
        }
    }
}
