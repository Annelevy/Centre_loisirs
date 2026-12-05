using Centre_loisirs.Singletons;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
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
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAjoutAdherent : Page
    {
        public PageAjoutAdherent()
        {
            InitializeComponent();
        }

        private async void btnCreerAdherent_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {
                Adherent adherent = new Adherent
                {
                    Nom = tbxNom.Text,
                    Prenom = tbxPrenom.Text,
                    Adresse = tbxAdresse.Text,
                    DateNaissance = cdpDateNaissance.Date.Value.DateTime
                };
                await SingletonAdherent.getInstance().ajouterAdherent(adherent.Nom, adherent.Prenom, adherent.Adresse, adherent.DateNaissance);
                //ptit message de succès
                infoBarSucces.Message = $"{adherent.NomComplet} ajouté avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.Navigate(typeof(PageAdherents));
            }
        }

        //Validation
        private bool validation()
        {
            bool valide = true;

            resetDescription();

            // Vide
            if (string.IsNullOrWhiteSpace(tbxNom.Text))
            {
                tbxNom.Description = "Le nom est requis";
                bordures(tbxNom, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(tbxPrenom.Text))
            {
                tbxPrenom.Description = "Le prénom est requis";
                bordures(tbxPrenom, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(tbxAdresse.Text))
            {
                tbxAdresse.Description = "L'adresse est requise";
                bordures(tbxAdresse, true);
                valide = false;
            }

            if (cdpDateNaissance.Date == null)
            {
                cdpDateNaissance.Description = "La date de naissance est requise";
                bordures(cdpDateNaissance, true);
                valide = false;
            }
            else if (cdpDateNaissance.Date.Value.DateTime > DateTime.Today.AddYears(-18))
            {
                cdpDateNaissance.Description = "L'adhérent doit avoir au moins 18 ans";
                bordures(cdpDateNaissance, true);
                valide = false;
            }

            return valide;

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

        private void resetDescription()
        {
            tbxNom.Description = "";
            tbxPrenom.Description = "";
            tbxAdresse.Description = "";
            cdpDateNaissance.Description = "";

            bordures(tbxNom, false);
            bordures(tbxPrenom, false);
            bordures(tbxAdresse, false);
            bordures(cdpDateNaissance, false);
        }
    }
}
