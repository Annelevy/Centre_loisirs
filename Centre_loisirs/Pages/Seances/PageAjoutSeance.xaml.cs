using Centre_loisirs.Singletons;
using Centre_loisirs.Pages.Activites;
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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Centre_loisirs.Classes;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Centre_loisirs.Pages.Seances
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageAjoutSeance : Page
    {
        private Activite activiteCourante;

        public PageAjoutSeance()
        {
            InitializeComponent();
            chargerActivites();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Activite activite)
            {
                activiteCourante = activite;
                afficherActiviteCourante();
            }
        }

        private async Task chargerActivites()
        {
            var activites = await SingletonActivite.getInstance().getActivites();

            cbxActivite.ItemsSource = activites;
            cbxActivite.DisplayMemberPath = "NomCombobox";
            cbxActivite.SelectedValuePath = "IdActivite";
        }

        private void afficherActiviteCourante()
        {
            if (activiteCourante == null) return;

            cbxActivite.SelectedValue = activiteCourante.IdActivite;
        }

        private async void btnCreerSeance_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {
                int idActivite = (int)cbxActivite.SelectedValue;
                DateTime dateHeure = DateTime.ParseExact(tbxDateHeure.Text, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                int placesMax = (int)nbrPlacesMax.Value;

                await SingletonSeance.getInstance().ajouterSeance(idActivite, dateHeure, placesMax);
                //ptit message de succès
                infoBarSucces.IsOpen = true;
                await Task.Delay(2000);
                infoBarSucces.IsOpen = false;
                Frame.GoBack();
            }
        }

        //Validation
        private bool validation()
        {
            bool valide = true;
            bool dateHeureValide = DateTime.TryParseExact(
                tbxDateHeure.Text,
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateHeure
            );

            resetDescription();

            if (string.IsNullOrWhiteSpace(tbxDateHeure.Text))
            {
                tbxDateHeure.Description = "La date et l'heure sont requis";
                bordures(tbxDateHeure, true);
                valide = false;
            }
            else if (!dateHeureValide)
            {
                tbxDateHeure.Description = "Veuillez entrer une date et une heure valides. Format attendu : AAAA-MM-JJ HH:MM:SS";
                bordures(tbxDateHeure, true);
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(nbrPlacesMax.Text))
            {
                nbrPlacesMax.Description = "Le nombre de places maximum est requis";
                bordures(nbrPlacesMax, true);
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
            tbxDateHeure.Description = "";
            nbrPlacesMax.Description = "";

            bordures(tbxDateHeure, false);
            bordures(nbrPlacesMax, false);
        }
    }
}
