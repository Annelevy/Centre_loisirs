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
    public sealed partial class PageChoixSeance : Page
    {
        public PageChoixSeance()
        {
            InitializeComponent();
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                var activites = await SingletonSeance.getInstance().getSeancesGroupeesParActivite();
                icActivites.ItemsSource = activites;
            }
            catch (MySqlException ex)
            {
                //
            }
            finally
            {
                prRing.Visibility = Visibility.Collapsed;
                prRing.IsActive = false;
            }
        }

        private async void btnInscrire_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int idSeance)
            {
                if (SessionUtilisateur.AdherentConnecte == null) return;

                string numero = SessionUtilisateur.AdherentConnecte.NumeroIdentification;

                try
                {
                    bool succes = await SingletonSeance.getInstance().inscrireAdherent(numero, idSeance);

                    if (succes)
                    {
                        //Message de succès
                        ContentDialog dialog = new ContentDialog
                        {
                            XamlRoot = this.XamlRoot,
                            Title = "Inscription",
                            Content = "Inscription réussie !",
                            CloseButtonText = "OK"
                        };
                        await dialog.ShowAsync();
                        await charger();
                    }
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
            }
        }

        private async void btnDesinscrire_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int idSeance)
            {
                if (SessionUtilisateur.AdherentConnecte == null) return;

                string numero = SessionUtilisateur.AdherentConnecte.NumeroIdentification;

                try
                {
                    bool succes = await SingletonSeance.getInstance().desinscrireAdherent(numero, idSeance);

                    if (succes)
                    {
                        ContentDialog dialog = new ContentDialog
                        {
                            XamlRoot = this.XamlRoot,
                            Title = "Désinscription",
                            Content = "Désinscription réussie !",
                            CloseButtonText = "OK"
                        };
                        await dialog.ShowAsync();
                        await charger();
                    }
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
            }
        }
    }
}
