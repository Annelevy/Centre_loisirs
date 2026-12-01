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
    public sealed partial class PageActivites : Page
    {
        public PageActivites()
        {
            InitializeComponent();
            gvActivites.ItemsSource = SingletonActivite.getInstance().ListeActivites;
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonActivite.getInstance().chargerActivites();
            }
            catch (MySqlException ex)
            {
                //message d'erreur eventuel
            }
            finally
            {
                prRing.Visibility = Visibility.Collapsed;
                prRing.IsActive = false;
            }
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnExporterActivites_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnAjouterActivite_Click(object sender, RoutedEventArgs e)
        {

        }

        private void gvActivites_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (SessionUtilisateur.EstAdmin)
            {
                var activite = e.ClickedItem as Activite;
                if (activite != null)
                {
                    Frame.Navigate(typeof(PageDetailsActivite), activite);
                }
            }
        }
    }
}
