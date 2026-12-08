using Centre_loisirs.Classes;
using Centre_loisirs.Pages;
using Centre_loisirs.Pages.Activites;
using Centre_loisirs.Pages.Adherents;
using Centre_loisirs.Pages.Categories;
using Centre_loisirs.Singletons;
using Centre_loisirs.Utilitaires;
using Centre_loisirs.Pages.Administrateurs;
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
using Windows.Devices.Enumeration;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs
{
   
    public sealed partial class MainWindow : Window
    {
        bool dialogueOuvert = false;
        public MainWindow()
        {
            InitializeComponent();
            GestionFenetre.FenetrePrincipale = this;
            mettreAJourMenu();
            afficherAccueil();
            navView.SelectedItem = iAccueil;

        }

        private async void navView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (dialogueOuvert)
                return;

            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "accueil":
                        afficherAccueil();
                        break;

                    case "connexionAdherent":
                        dialogueOuvert = true;
                        try { await connecterAdherent(); }
                        finally { dialogueOuvert = false; }
                        sender.SelectedItem = null; 
                        break;

                    case "connexionAdmin":
                        dialogueOuvert = true;
                        try { await connecterAdministrateur(); }
                        finally { dialogueOuvert = false; }
                        sender.SelectedItem = null;
                        break;

                    case "deconnexion":
                        dialogueOuvert = true;
                        try { await deconnecter(); }
                        finally { dialogueOuvert = false; }
                        sender.SelectedItem = null;
                        break;

                    
                    case "administrateurs":
                    case "adherents":
                    case "gestionActivites":
                    case "categories":
                    case "statistiques":
                        if (!SessionUtilisateur.EstAdministrateur)
                        {
                            dialogueOuvert = true;
                            try { await afficherMessage("Accès refusé", "Cette page est réservée à l'administrateur."); }
                            finally { dialogueOuvert = false; }
                            break;
                        }
                        allerVersPageAdministrateur(item.Tag.ToString());
                        break;

                    default:
                        break;
                }
            }
        }

        private void allerVersPageAdministrateur(string tag)
        {
            switch (tag)
            {
                case "administrateurs":
                    if (mainFrame.Content == null || mainFrame.CurrentSourcePageType != typeof(PageAjoutAdministrateur))
                        mainFrame.Navigate(typeof(PageAjoutAdministrateur));
                    break;

                case "adherents":
                    if (mainFrame.Content == null || mainFrame.CurrentSourcePageType != typeof(PageAdherents))
                        mainFrame.Navigate(typeof(PageAdherents));
                    break;

                case "gestionActivites":
                    if (mainFrame.Content == null || mainFrame.CurrentSourcePageType != typeof(PageActivites))
                        mainFrame.Navigate(typeof(PageActivites));
                    break;

                case "statistiques":
                    if (mainFrame.Content == null || mainFrame.CurrentSourcePageType != typeof(PageStatistiques))
                        mainFrame.Navigate(typeof(PageStatistiques));
                    break;

                case "categories":
                    if (mainFrame.Content == null || mainFrame.CurrentSourcePageType != typeof(PageCategories))
                        mainFrame.Navigate(typeof(PageCategories));
                    break;

                default:
                    break;
            }
        }


        private void afficherAccueil()
        {
            mainFrame.Navigate(typeof(PageAccueil));
            mainFrame.BackStack.Clear();      
            navView.IsBackEnabled = false;
        }

        private void navView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            if (mainFrame.CanGoBack)
                mainFrame.GoBack();
        }

        
        private void mainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            navView.IsBackEnabled = mainFrame.CanGoBack;
        }

        
        private void mettreAJourMenu()
        {
            bool connecte = SessionUtilisateur.EstConnecte;
            Visibility visibiliteAdmin = SessionUtilisateur.EstAdministrateur ? Visibility.Visible : Visibility.Collapsed;

            iConnexionAdherent.Visibility = connecte ? Visibility.Collapsed : Visibility.Visible;
            iConnexionAdmin.Visibility = connecte ? Visibility.Collapsed : Visibility.Visible;
            iDeconnexion.Visibility = connecte ? Visibility.Visible : Visibility.Collapsed;

            hdrAdmin.Visibility = visibiliteAdmin;
            iAdministrateurs.Visibility = visibiliteAdmin;
            iAdherents.Visibility = visibiliteAdmin;
            iGestionActivites.Visibility = visibiliteAdmin;
            iCategories.Visibility = visibiliteAdmin;
            iStatistiques.Visibility = visibiliteAdmin;

            tblUtilisateur.Text = SessionUtilisateur.Description;
        }

        private async Task afficherMessage(string titre, string message)
        {
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = navView.XamlRoot, 
                Title = titre,
                Content = message,
                CloseButtonText = "OK"
            };
            await dialog.ShowAsync();
        }

       
        private TextBlock creerTexteErreur()
        {
            return new TextBlock
            {
                Foreground = new SolidColorBrush(Microsoft.UI.Colors.Red),
                TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed
            };
        }

       
        private async Task connecterAdministrateur()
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

            if (SessionUtilisateur.EstConnecte)
            {
                await afficherMessage("Connexion impossible",
                    "Un utilisateur est déjà connecté. Veuillez d'abord vous déconnecter.");
                return;
            }

            TextBox tbxNomUtilisateur = new TextBox { Header = "Nom d'utilisateur" };
            TextBlock tblErreurNom = creerTexteErreur();
            PasswordBox pwdMotDePasse = new PasswordBox { Header = "Mot de passe" };
            TextBlock tblErreurMotDePasse = creerTexteErreur();
            TextBlock tblErreurConnexion = creerTexteErreur();

            //temporaire
            tbxNomUtilisateur.Text = "admin";
            pwdMotDePasse.Password = "1234";

            StackPanel contenu = new StackPanel { Spacing = 6, Width = 320 };
            contenu.Children.Add(prRing);
            contenu.Children.Add(tbxNomUtilisateur);
            contenu.Children.Add(tblErreurNom);
            contenu.Children.Add(pwdMotDePasse);
            contenu.Children.Add(tblErreurMotDePasse);
            contenu.Children.Add(tblErreurConnexion);

            bool connexionReussie = false;

            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = navView.XamlRoot,
                Title = "Connexion administrateur",
                Content = contenu,
                PrimaryButtonText = "Se connecter",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary
            };

           
            dialog.PrimaryButtonClick += async (s, args) =>
            {
                prRing.Visibility = Visibility.Visible;
                prRing.IsActive = true;

                var deferral = args.GetDeferral();

                tblErreurNom.Visibility = Visibility.Collapsed;
                tblErreurMotDePasse.Visibility = Visibility.Collapsed;
                tblErreurConnexion.Visibility = Visibility.Collapsed;

                bool valide = true;

                if (string.IsNullOrWhiteSpace(tbxNomUtilisateur.Text))
                {
                    tblErreurNom.Text = "Le nom d'utilisateur est obligatoire.";
                    tblErreurNom.Visibility = Visibility.Visible;
                    valide = false;
                }
                if (string.IsNullOrWhiteSpace(pwdMotDePasse.Password))
                {
                    tblErreurMotDePasse.Text = "Le mot de passe est obligatoire.";
                    tblErreurMotDePasse.Visibility = Visibility.Visible;
                    valide = false;
                }

                if (valide)
                {
                    try
                    {
                        bool identifiantsCorrects = await SingletonAdministrateur.getInstance()
                            .verifierAdministrateur(tbxNomUtilisateur.Text.Trim(), pwdMotDePasse.Password);

                        if (identifiantsCorrects)
                        {
                            SessionUtilisateur.ConnecterAdministrateur(tbxNomUtilisateur.Text.Trim());
                            connexionReussie = true;
                        }
                        else
                        {
                            tblErreurConnexion.Text = "Les informations entrées ne correspondent pas.";
                            tblErreurConnexion.Visibility = Visibility.Visible;
                            valide = false;
                        }
                    }
                    catch (MySqlException ex)
                    {
                        tblErreurConnexion.Text = "Erreur de base de données : " + ex.Message;
                        tblErreurConnexion.Visibility = Visibility.Visible;
                        valide = false;
                    }
                    finally
                    {
                        prRing.Visibility = Visibility.Collapsed;
                        prRing.IsActive = false;
                    }
                }

                args.Cancel = !valide;
                deferral.Complete();
            };

            await dialog.ShowAsync();

            if (connexionReussie)
            {
                mettreAJourMenu();
                afficherAccueil();
            }
        }

        
        private async Task connecterAdherent()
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

            if (SessionUtilisateur.EstConnecte)
            {
                await afficherMessage("Connexion impossible",
                    "Un utilisateur est déjà connecté. Veuillez d'abord vous déconnecter.");
                return;
            }

            TextBox tbxNumero = new TextBox
            {
                Header = "Numéro d'identification",
                PlaceholderText = "Ex : JT-1995-437",
                //temporaire
                Text = "AT-1995-136"
            };
            TextBlock tblErreurNumero = creerTexteErreur();
            TextBlock tblErreurConnexion = creerTexteErreur();

            StackPanel contenu = new StackPanel { Spacing = 6, Width = 320 };
            contenu.Children.Add(prRing);
            contenu.Children.Add(tbxNumero);
            contenu.Children.Add(tblErreurNumero);
            contenu.Children.Add(tblErreurConnexion);

            bool connexionReussie = false;

            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = navView.XamlRoot,
                Title = "Connexion adhérent",
                Content = contenu,
                PrimaryButtonText = "Se connecter",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary
            };

            dialog.PrimaryButtonClick += async (s, args) =>
            {
                prRing.Visibility = Visibility.Visible;
                prRing.IsActive = true;

                var deferral = args.GetDeferral();

                tblErreurNumero.Visibility = Visibility.Collapsed;
                tblErreurConnexion.Visibility = Visibility.Collapsed;

                bool valide = true;

                if (string.IsNullOrWhiteSpace(tbxNumero.Text))
                {
                    tblErreurNumero.Text = "Le numéro d'identification est obligatoire.";
                    tblErreurNumero.Visibility = Visibility.Visible;
                    valide = false;
                }

                if (valide)
                {
                    try
                    {
                        Adherent adherent = await SingletonAdherent.getInstance().trouverAdherent(tbxNumero.Text.Trim());

                        if (adherent != null)
                        {
                            SessionUtilisateur.ConnecterAdherent(adherent);
                            connexionReussie = true;
                        }
                        else
                        {
                            tblErreurConnexion.Text = "Aucun adhérent ne correspond à ce numéro.";
                            tblErreurConnexion.Visibility = Visibility.Visible;
                            valide = false;
                        }
                    }
                    catch (MySqlException ex)
                    {
                        tblErreurConnexion.Text = "Erreur de base de données : " + ex.Message;
                        tblErreurConnexion.Visibility = Visibility.Visible;
                        valide = false;
                    }
                    finally
                    {
                        prRing.Visibility = Visibility.Collapsed;
                        prRing.IsActive = false;
                    }
                }

                args.Cancel = !valide;
                deferral.Complete();
            };

            await dialog.ShowAsync();

            if (connexionReussie)
            {
                mettreAJourMenu();
                afficherAccueil();
            }
        }

       
        private async Task deconnecter()
        {
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = navView.XamlRoot,
                Title = "Déconnexion",
                Content = "Voulez-vous vraiment vous déconnecter ?",
                PrimaryButtonText = "Se déconnecter",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                SessionUtilisateur.Deconnecter();
                mettreAJourMenu();
                afficherAccueil();
            }
        }
    }    
}
