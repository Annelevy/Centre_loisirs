using Centre_loisirs;
using Centre_loisirs.Singletons;
using Microsoft.UI;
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
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GestionFenetre.FenetrePrincipale = this;
            mainFrame.Navigate(typeof(PageActivites));
        }

        private void gestion_clic_item_menu(object sender, RoutedEventArgs e)
        {
            var item = sender as MenuFlyoutItem;
            if (item == null) return;

            switch (item.Tag)
            {
                case "activites":
                    mainFrame.Navigate(typeof(PageActivites));
                    break;
                case "ajoutActivite":
                    mainFrame.Navigate(typeof(PageAjoutActivite));
                    break;
                case "modifierActivite":
                    mainFrame.Navigate(typeof(PageModifierActivite));
                    break;
                case "detailsActivite":
                    mainFrame.Navigate(typeof(PageDetailsActivite));
                    break;

                case "adherents":
                    mainFrame.Navigate(typeof(PageAdherents));
                    break;
                case "ajoutAdherent":
                    mainFrame.Navigate(typeof(PageAjoutAdherent));
                    break;
                case "modifierAdherent":
                    mainFrame.Navigate(typeof(PageModifierAdherent));
                    break;
                case "detailsAdherent":
                    mainFrame.Navigate(typeof(PageDetailsAdherent));
                    break;

                case "ajoutSeance":
                    mainFrame.Navigate(typeof(PageAjoutSeance));
                    break;
                case "modifierSeance":
                    mainFrame.Navigate(typeof(PageModifierSeance));
                    break;
                case "detailsSeance":
                    mainFrame.Navigate(typeof(PageDetailsSeance));
                    break;

                case "categories":
                    mainFrame.Navigate(typeof(PageCategories));
                    break;

                case "ajoutAdmin":
                    mainFrame.Navigate(typeof(PageAjoutAdministrateur));
                    break;

                case "statistiques":
                    mainFrame.Navigate(typeof(PageStatistiques));
                    break;

                case "choixSeance":
                    mainFrame.Navigate(typeof(PageChoixSeance));
                    break;
            }
        }

        private async void btnConnexion_Click(object sender, RoutedEventArgs e)
        {
            var choix = new ContentDialog
            {
                XamlRoot = this.Content.XamlRoot,
                Title = "Se connecter en tant que :",
                PrimaryButtonText = "Adhérent",
                SecondaryButtonText = "Administrateur",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary
            };

            var result = await choix.ShowAsync();

            if (result == ContentDialogResult.Primary)
                await connexionAdherent();
            else if (result == ContentDialogResult.Secondary)
                await connexionAdmin();
        }

        private async void btnDeconnexion_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = this.Content.XamlRoot,
                Title = "Déconnexion",
                Content = "Voulez-vous vraiment vous déconnecter ?",
                PrimaryButtonText = "Oui",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                txtUtilisateurConnecte.Text = "Aucun utilisateur connecté";
                cacherMenusAdmin();
                btnConnexion.Visibility = Visibility.Visible;
                btnDeconnexion.Visibility = Visibility.Collapsed;
                barreInfoUtilisateur.Background = new SolidColorBrush(Colors.LightGray);

                menuBarPrincipal.Visibility = Visibility.Collapsed;

                mainFrame.Navigate(typeof(PageActivites));
            }
        }

        private async Task connexionAdherent()
        {
            var prRing = new ProgressRing
            {
                Width = 40,
                Height = 40,
                IsActive = false,
                Visibility = Visibility.Collapsed,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            };

            var tbxNumero = new TextBox
            {
                Header = "Numéro d'identification",
                PlaceholderText = "Entrez votre numéro"
            };

            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(prRing);
            panel.Children.Add(tbxNumero);

            var dialog = new ContentDialog
            {
                XamlRoot = this.Content.XamlRoot,
                Title = "Connexion adhérent",
                PrimaryButtonText = "Connexion",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary,
                Content = panel
            };

            //empêcher la fermeture par défaut de la boite
            dialog.PrimaryButtonClick += async (s, args) =>
            {
                args.Cancel = true;

                if (!validationAdherent(tbxNumero))
                    return;

                //vérifier dans la base
                prRing.Visibility = Visibility.Visible;
                prRing.IsActive = true;

                try
                {
                    if(await SingletonAdherent.getInstance().verifierAdherent(tbxNumero.Text))
                    {
                        //autoriser la fermeture
                        args.Cancel = false;
                        dialog.Hide();

                        txtUtilisateurConnecte.Text = "Adhérent +nom connecté";
                        btnConnexion.Visibility = Visibility.Collapsed;
                        btnDeconnexion.Visibility = Visibility.Visible;
                        barreInfoUtilisateur.Background = new SolidColorBrush(Colors.Green);
                        afficherMenusAdherent();
                    }
                    else
                    {
                        tbxNumero.Description = "Numéro d'identification incorrect.";
                        bordures(tbxNumero, true);
                    }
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
            };

            await dialog.ShowAsync();
        }

        private async Task connexionAdmin()
        {
            var prRing = new ProgressRing
            {
                Width = 40,
                Height = 40,
                IsActive = false,
                Visibility = Visibility.Collapsed,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            };

            var tbxNom = new TextBox
            {
                Header = "Nom d'utilisateur",
                PlaceholderText = "Entrez votre nom d'utilisateur"
            };

            var pbxMdp = new PasswordBox
            {
                Header = "Mot de passe",
                PlaceholderText = "Entrez votre mot de passe"
            };

            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(prRing);
            panel.Children.Add(tbxNom);
            panel.Children.Add(pbxMdp);

            var dialog = new ContentDialog
            {
                XamlRoot = this.Content.XamlRoot,
                Title = "Connexion administrateur",
                PrimaryButtonText = "Connexion",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary,
                Content = panel
            };

            //empêcher la fermeture par défaut de la boite
            dialog.PrimaryButtonClick += async (s, args) =>
            {
                args.Cancel = true;

                if (!validationAdmin(tbxNom, pbxMdp))
                    return;

                //vérifier dans la base
                prRing.Visibility = Visibility.Visible;
                prRing.IsActive = true;

                try
                {
                    if (await SingletonAdministrateur.getInstance().verifierAdmin(tbxNom.Text, pbxMdp.Password))
                    {
                        //autoriser la fermeture
                        args.Cancel = false;
                        dialog.Hide();

                        txtUtilisateurConnecte.Text = "Administrateur connecté";
                        btnConnexion.Visibility = Visibility.Collapsed;
                        btnDeconnexion.Visibility = Visibility.Visible;
                        barreInfoUtilisateur.Background = new SolidColorBrush(Colors.Green);
                        afficherMenusAdmin();
                    }
                    else
                    {
                        tbxNom.Description = "Nom d'utilisateur ou mot de passe incorrect.";
                        bordures(tbxNom, true);
                        bordures(pbxMdp, true);
                    }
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
            };

            await dialog.ShowAsync();
        }

        private bool validationAdherent(TextBox tbxNumero)
        {
            bool valide = true;

            tbxNumero.Description = "";
            bordures(tbxNumero, false);

            if (string.IsNullOrWhiteSpace(tbxNumero.Text))
            {
                tbxNumero.Description = "Le numéro d'identification est obligatoire.";
                bordures(tbxNumero, true);
                valide = false;
            }

            return valide;
        }

        private bool validationAdmin(TextBox tbxNom, PasswordBox pbxMdp)
        {
            bool valide = true;

            tbxNom.Description = "";
            pbxMdp.Description = "";
            bordures(tbxNom, false);
            bordures(pbxMdp, false);

            if (string.IsNullOrWhiteSpace(tbxNom.Text))
            {
                tbxNom.Description = "Le nom d'utilisateur est obligatoire.";
                bordures(tbxNom, true);
                valide = false;
            }

            if (string.IsNullOrEmpty(pbxMdp.Password))
            {
                pbxMdp.Description = "Le mot de passe est obligatoire.";
                bordures(pbxMdp, true);
                valide = false;
            }

            return valide;
        }

        private void afficherMenusAdmin()
        {
            mbiAdherents.Visibility = Visibility.Visible;
            mbiSeances.Visibility = Visibility.Visible;
            mbiCategories.Visibility = Visibility.Visible;
            mbiAdministrateurs.Visibility = Visibility.Visible;
            mbiStatistiques.Visibility = Visibility.Visible;
        }

        private void afficherMenusAdherent()
        {
            mfiChoixSeance.Visibility = Visibility.Visible;
        }

        private void cacherMenusAdmin()
        {
            mbiCategories.Visibility = Visibility.Collapsed;
            mfiAjoutActivite.Visibility = Visibility.Collapsed;
            mfiModifierActivite.Visibility = Visibility.Collapsed;
            mfiAjoutAdherent.Visibility = Visibility.Collapsed;
            mfiModifierAdherent.Visibility = Visibility.Collapsed;
            mfiAjoutSeance.Visibility = Visibility.Collapsed;
            mfiModifierSeance.Visibility = Visibility.Collapsed;
            mfiChoixSeance.Visibility = Visibility.Collapsed;
            mbiCategories.Visibility = Visibility.Collapsed;
            mbiAdministrateurs.Visibility = Visibility.Collapsed;
        }

        private void bordures(Control control, bool erreur)
        {
            if (erreur)
            {
                control.BorderBrush = new SolidColorBrush(Colors.Red);
                control.BorderThickness = new Thickness(1);
            }
            else
            {
                control.BorderBrush = new SolidColorBrush(Colors.Gray);
                control.BorderThickness = new Thickness(0.5);
            }
        }
    }
}
