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
    public sealed partial class PageAjoutAdministrateur : Page
    {
        public PageAjoutAdministrateur()
        {
            InitializeComponent();
        }

        private async void btnCreerAdministrateur_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {
                Administrateur administrateur = new Administrateur
                {
                    NomUtilisateur = tbxNomUtilisateur.Text,
                    MotDePasse = pbxMotDePasse.Password
                };
                await SingletonAdministrateur.getInstance().ajouterAdministrateur(administrateur.NomUtilisateur, administrateur.MotDePasse);
                //ptit message de succès
                infoBarSucces.Message = $"{administrateur.NomUtilisateur} ajouté avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.Navigate(typeof(PageActivites));
            }
        }

        //Validation
        private bool validation()
        {
            bool valide = true;

            resetDescription();

            // Vide
            if (string.IsNullOrWhiteSpace(tbxNomUtilisateur.Text))
            {
                tbxNomUtilisateur.Description = "Le nom d'utilisateur est requis";
                bordures(tbxNomUtilisateur, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(pbxMotDePasse.Password))
            {
                pbxMotDePasse.Description = "Le mot de passe est requis";
                bordures(pbxMotDePasse, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(pbxConfirmationMotDePasse.Password))
            {
                pbxConfirmationMotDePasse.Description = "La confirmation du mot de passe est requise";
                bordures(pbxConfirmationMotDePasse, true);
                valide = false;
            }

            if (pbxMotDePasse.Password != pbxConfirmationMotDePasse.Password)
            {
                pbxConfirmationMotDePasse.Description = "Les mots de passe ne correspondent pas";
                bordures(pbxConfirmationMotDePasse, true);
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
            tbxNomUtilisateur.Description = "";
            pbxMotDePasse.Description = "";
            pbxConfirmationMotDePasse.Description = "";

            bordures(tbxNomUtilisateur, false);
            bordures(pbxMotDePasse, false);
            bordures(pbxConfirmationMotDePasse, false);
        }
    }
}
