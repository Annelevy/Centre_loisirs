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
using System.Text.RegularExpressions;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs.Pages.Administrateurs
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAjoutAdministrateur : Page
    {
        string expressionNomUtilisateur = @"^[A-Za-z0-9._\-]{3,50}$";

        public PageAjoutAdministrateur()
        {
            InitializeComponent();
        }

        
        private void cacherErreurs()
        {
            tblErreurNomUtilisateur.Visibility = Visibility.Collapsed;
            tblErreurMotDePasse.Visibility = Visibility.Collapsed;
            tblErreurConfirmation.Visibility = Visibility.Collapsed;
            tblErreurGenerale.Visibility = Visibility.Collapsed;
        }

       
        private bool formulaireValide()
        {
            cacherErreurs();
            bool valide = true;

            
            string nomUtilisateur = tbxNomUtilisateur.Text.Trim();
            if (string.IsNullOrWhiteSpace(nomUtilisateur))
            {
                tblErreurNomUtilisateur.Text = "Le nom d'utilisateur est obligatoire.";
                tblErreurNomUtilisateur.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (!Regex.IsMatch(nomUtilisateur, expressionNomUtilisateur))
            {
                tblErreurNomUtilisateur.Text = "Le nom d'utilisateur doit contenir de 3 à 50 caractères : lettres, chiffres, point, tiret ou soulignement, sans espace.";
                tblErreurNomUtilisateur.Visibility = Visibility.Visible;
                valide = false;
            }

           
            string motDePasse = pwdMotDePasse.Password;
            if (string.IsNullOrWhiteSpace(motDePasse))
            {
                tblErreurMotDePasse.Text = "Le mot de passe est obligatoire.";
                tblErreurMotDePasse.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (motDePasse.Length < 6)
            {
                tblErreurMotDePasse.Text = "Le mot de passe doit contenir au moins 6 caractères.";
                tblErreurMotDePasse.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (motDePasse.Contains(" "))
            {
                tblErreurMotDePasse.Text = "Le mot de passe ne doit pas contenir d'espace.";
                tblErreurMotDePasse.Visibility = Visibility.Visible;
                valide = false;
            }

            
            string confirmation = pwdConfirmation.Password;
            if (string.IsNullOrWhiteSpace(confirmation))
            {
                tblErreurConfirmation.Text = "Veuillez confirmer le mot de passe.";
                tblErreurConfirmation.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (!confirmation.Equals(motDePasse))
            {
                tblErreurConfirmation.Text = "La confirmation ne correspond pas au mot de passe.";
                tblErreurConfirmation.Visibility = Visibility.Visible;
                valide = false;
            }

            return valide;
        }

        private async void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (!formulaireValide())
                return;

            string nomUtilisateur = tbxNomUtilisateur.Text.Trim();
            string motDePasse = pwdMotDePasse.Password;

            btnEnregistrer.IsEnabled = false; 
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonAdministrateur.getInstance().ajouterAdministrateur(nomUtilisateur, motDePasse);

                
                tbxNomUtilisateur.Text = "";
                pwdMotDePasse.Password = "";
                pwdConfirmation.Password = "";

                ContentDialog dialogSucces = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Administrateur ajouté",
                    Content = $"Le compte « {nomUtilisateur} » a bien été créé.",
                    CloseButtonText = "OK"
                };
                await dialogSucces.ShowAsync();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) 
                {
                    tblErreurNomUtilisateur.Text = "Ce nom d'utilisateur existe déjà.";
                    tblErreurNomUtilisateur.Visibility = Visibility.Visible;
                }
                else
                {
                    tblErreurGenerale.Text = "Impossible d'ajouter l'administrateur : " + ex.Message;
                    tblErreurGenerale.Visibility = Visibility.Visible;
                }
            }
            finally
            {
                prRing.IsActive = false;
                prRing.Visibility = Visibility.Collapsed;
                btnEnregistrer.IsEnabled = true;
            }
        }
    }
}
