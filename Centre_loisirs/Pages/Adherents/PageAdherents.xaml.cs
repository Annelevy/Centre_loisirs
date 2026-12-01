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
    public sealed partial class PageAdherents : Page
    {
        public PageAdherents()
        {
            InitializeComponent();
            gvAdherents.ItemsSource = SingletonAdherent.getInstance().ListeAdherents;
            charger();
        }

        private async Task charger()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonAdherent.getInstance().chargerAdherents();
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

        private void btnAjouterAdherent_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnExporterAdherents_Click(object sender, RoutedEventArgs e)
        {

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

        private void gvAdherents_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (SessionUtilisateur.EstAdmin)
            {
                var adherent = e.ClickedItem as Adherent;
                if (adherent != null)
                {
                    Frame.Navigate(typeof(PageDetailsAdherent), adherent);
                }
            }
        }
    }
}
