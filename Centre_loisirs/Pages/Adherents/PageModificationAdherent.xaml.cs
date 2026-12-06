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
using System.Text.RegularExpressions;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs.Pages.Adherents
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageModificationAdherent : Page
    {
        string expressionNom = @"^[A-Za-zÀ-ÖØ-öø-ÿ' \-]+$";
        string numeroAdherent = "";
        public PageModificationAdherent()
        {
            InitializeComponent();
            calendarDatePkrNaissance.MaxDate = DateTime.Today;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Adherent adherent)
            {
                numeroAdherent = adherent.NumeroIdentification;
                tbxNumero.Text = adherent.NumeroIdentification;
                tbxNom.Text = adherent.Nom;
                tbxPrenom.Text = adherent.Prenom;
                tbxAdresse.Text = adherent.Adresse;
                calendarDatePkrNaissance.Date = adherent.DateNaissance;
            }
            else if (this.Frame.CanGoBack)
            {
                this.Frame.GoBack();
            }
        }

        
        private void cacherErreurs()
        {
            tblErreurNom.Visibility = Visibility.Collapsed;
            tblErreurPrenom.Visibility = Visibility.Collapsed;
            tblErreurAdresse.Visibility = Visibility.Collapsed;
            tblErreurDateNaissance.Visibility = Visibility.Collapsed;
            tblErreurGenerale.Visibility = Visibility.Collapsed;
        }

        
        private bool formulaireValide()
        {
            cacherErreurs();
            bool valide = true;

            
            string nom = tbxNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom))
            {
                tblErreurNom.Text = "Le nom est obligatoire.";
                tblErreurNom.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (!Regex.IsMatch(nom, expressionNom))
            {
                tblErreurNom.Text = "Le nom ne peut contenir que des lettres, des espaces, des apostrophes et des traits d'union.";
                tblErreurNom.Visibility = Visibility.Visible;
                valide = false;
            }

           
            string prenom = tbxPrenom.Text.Trim();
            if (string.IsNullOrWhiteSpace(prenom))
            {
                tblErreurPrenom.Text = "Le prénom est obligatoire.";
                tblErreurPrenom.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (!Regex.IsMatch(prenom, expressionNom))
            {
                tblErreurPrenom.Text = "Le prénom ne peut contenir que des lettres, des espaces, des apostrophes et des traits d'union.";
                tblErreurPrenom.Visibility = Visibility.Visible;
                valide = false;
            }

            
            string adresse = tbxAdresse.Text.Trim();
            if (string.IsNullOrWhiteSpace(adresse))
            {
                tblErreurAdresse.Text = "L'adresse est obligatoire.";
                tblErreurAdresse.Visibility = Visibility.Visible;
                valide = false;
            }
            else if (adresse.Length < 5)
            {
                tblErreurAdresse.Text = "L'adresse doit contenir au moins 5 caractères.";
                tblErreurAdresse.Visibility = Visibility.Visible;
                valide = false;
            }

            
            if (!calendarDatePkrNaissance.Date.HasValue)
            {
                tblErreurDateNaissance.Text = "La date de naissance est obligatoire.";
                tblErreurDateNaissance.Visibility = Visibility.Visible;
                valide = false;
            }
            else
            {
                DateTime dateNaissance = calendarDatePkrNaissance.Date.Value.Date;
                if (dateNaissance > DateTime.Today)
                {
                    tblErreurDateNaissance.Text = "La date de naissance ne peut pas être dans le futur.";
                    tblErreurDateNaissance.Visibility = Visibility.Visible;
                    valide = false;
                }
                else if (dateNaissance.AddYears(18) > DateTime.Today)
                {
                    tblErreurDateNaissance.Text = "L'adhérent doit avoir au moins 18 ans.";
                    tblErreurDateNaissance.Visibility = Visibility.Visible;
                    valide = false;
                }
            }

            return valide;
        }

        private async void btnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (!formulaireValide())
                return;

            string nom = tbxNom.Text.Trim();
            string prenom = tbxPrenom.Text.Trim();
            string adresse = tbxAdresse.Text.Trim();
            DateTime dateNaissance = calendarDatePkrNaissance.Date.Value.Date;

            btnEnregistrer.IsEnabled = false; 
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonAdherent.getInstance().modifierAdherent(numeroAdherent, nom, prenom, adresse, dateNaissance);

                ContentDialog dialogSucces = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Adhérent modifié",
                    Content = $"Les informations de {prenom} {nom} ont bien été enregistrées.",
                    CloseButtonText = "OK"
                };
                await dialogSucces.ShowAsync();

                
                if (this.Frame.CanGoBack)
                    this.Frame.GoBack();
            }
            catch (MySqlException ex)
            {
                tblErreurGenerale.Text = "Impossible de modifier l'adhérent : " + ex.Message;
                tblErreurGenerale.Visibility = Visibility.Visible;
            }
            finally
            {
                prRing.IsActive = false;
                prRing.Visibility = Visibility.Collapsed;
                btnEnregistrer.IsEnabled = true;
            }
        }

        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame.CanGoBack)
                this.Frame.GoBack();
        }
    }
}
