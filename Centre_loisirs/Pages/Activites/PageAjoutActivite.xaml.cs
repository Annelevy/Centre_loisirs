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
using System.Text.RegularExpressions;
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
    public sealed partial class PageAjoutActivite : Page
    {
        public PageAjoutActivite()
        {
            InitializeComponent();
            chargerCategories();
        }

        private async Task chargerCategories()
        {
            var categories = await SingletonCategorie.getInstance().getCategories();

            cbxCategorie.ItemsSource = categories;
            cbxCategorie.DisplayMemberPath = "Nom";
            cbxCategorie.SelectedValuePath = "IdCategorie";
        }
        
        private async void btnCreerActivite_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {
                string nom = tbxNom.Text;
                int categorie = 0;
                double cout = nbrCoutOrganisation.Value;
                double prix = nbrPrixVente.Value;
                string url = tbxImageUrl.Text;

                if (cbxCategorie.SelectedValue is int idCategorie)
                {
                    categorie = idCategorie;
                }

                Activite activite = new Activite
                {
                    Nom = nom,
                    IdCategorie = categorie,
                    CoutOrganisation = (decimal)cout,
                    PrixVente = (decimal)prix,
                    ImageUrl = url
                };
                await SingletonActivite.getInstance().ajouterActivite
                (
                    activite.Nom, activite.IdCategorie, 
                    activite.CoutOrganisation,
                    activite.PrixVente, activite.ImageUrl
                );
                //ptit message de succès
                infoBarSucces.Message = $"{activite.Nom} ajouté avec succès.";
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
            if (string.IsNullOrWhiteSpace(tbxNom.Text))
            {
                tbxNom.Description = "Le nom est requis";
                bordures(tbxNom, true);
                valide = false;
            }

            if (cbxCategorie.SelectedItem == null)
            {
                cbxCategorie.Description = "La catégorie est requise";
                bordures(cbxCategorie, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(nbrCoutOrganisation.Text))
            {
                nbrCoutOrganisation.Description = "Le coût d'organisation est requis";
                bordures(nbrCoutOrganisation, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(nbrPrixVente.Text))
            {
                nbrPrixVente.Description = "Le prix de vente est requis";
                bordures(nbrPrixVente, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(tbxImageUrl.Text))
            {
                tbxImageUrl.Description = "L'URL de l'image est requis";
                bordures(tbxImageUrl, true);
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
            cbxCategorie.Description = "";
            tbxImageUrl.Description = "";
            nbrCoutOrganisation.Description = "";
            nbrPrixVente.Description = "";

            bordures(tbxNom, false);
            bordures(cbxCategorie, false);
            bordures(tbxImageUrl, false);
            bordures(nbrCoutOrganisation, false);
            bordures(nbrPrixVente, false);
        }
    }
}
