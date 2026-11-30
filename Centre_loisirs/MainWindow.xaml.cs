using Centre_loisirs;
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
    }
}
