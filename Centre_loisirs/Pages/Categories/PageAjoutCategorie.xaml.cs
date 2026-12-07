using Centre_loisirs.Classes;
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

namespace Centre_loisirs.Pages.Categories
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAjoutCategorie : Page
    {
        public PageAjoutCategorie()
        {
            InitializeComponent();
        }

        private async void btnCreerCategorie_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {
                Categorie categorie = new Categorie
                {
                    Nom = tbxNom.Text
                };
                await SingletonCategorie.getInstance().ajouterCategorie
                (
                    categorie.Nom
                );
                //ptit message de succès
                infoBarSucces.Message = $"{categorie.Nom} ajouté avec succès.";
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.Navigate(typeof(PageCategories));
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

            bordures(tbxNom, false);
        }
    }
}
