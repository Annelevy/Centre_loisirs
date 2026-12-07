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
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    public sealed partial class PageModifierSeance : Page
    {
        private Seance seanceCourante;

        public PageModifierSeance()
        {
            InitializeComponent();
            chargerActivites();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Seance seance)
            {
                seanceCourante = seance;
                afficherSeance();
            }
        }

        private async Task chargerActivites()
        {
            var activites = await SingletonActivite.getInstance().getActivites();

            cbxActivite.ItemsSource = activites;
            cbxActivite.DisplayMemberPath = "Nom";
            cbxActivite.SelectedValuePath = "IdActivite";
        }

        private void afficherSeance()
        {
            if (seanceCourante == null) return;

            cbxActivite.SelectedValue = seanceCourante.IdActivite;
            tbxDateHeure.Text = seanceCourante.DateHeure.ToString();
            nbrPlacesDisponibles.Value = seanceCourante.PlacesDisponibles;
            nbrPlacesMax.Value = seanceCourante.PlacesMax;
        }

        private async void btnModifierSeance_Click(object sender, RoutedEventArgs e)
        {
            if (validation())
            {

                try
                {
                    DateTime dateHeure = DateTime.ParseExact(
                        tbxDateHeure.Text,
                        "yyyy-MM-dd HH:mm:ss",
                        CultureInfo.InvariantCulture
                    );

                    await SingletonSeance.getInstance().modifierSeance
                    (
                        seanceCourante.IdSeance,
                        dateHeure,
                        (int)nbrPlacesMax.Value
                    );
                    //ptit message de succès
                    infoBarSucces.Message = $"Séance modifiée avec succès.";
                    infoBarSucces.IsOpen = true;
                    await Task.Delay(2000);
                    infoBarSucces.IsOpen = false;
                    Frame.GoBack();
                }
                catch (MySqlException ex)
                {
                    nbrPlacesMax.Description = ex.Message;
                    bordures(nbrPlacesMax, true);
                }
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
                tbxDateHeure.Description = "Veuillez entrer une date valide. Format attendu : 2026-03-15 10:00:00";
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
