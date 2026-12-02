using Centre_loisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public sealed partial class PageDetailsSeance : Page
    {
        private Seance seanceCourante;
        private ObservableCollection<Adherent> listeParticipants = new ObservableCollection<Adherent>();

        public PageDetailsSeance()
        {
            InitializeComponent();
            gvParticipants.ItemsSource = listeParticipants;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is int idSeance)
            {
                chargerSeance(idSeance);
            }
        }

        private async Task chargerSeance(int idSeance)
        {
            seanceCourante = await SingletonSeance.getInstance().getSeance(idSeance);
            if (seanceCourante == null) return;

            txtActivite.Text = seanceCourante.NomActivite;
            txtDateHeure.Text = seanceCourante.DateHeure.ToString("dd/MM/yyyy HH:mm");
            txtPlacesDisponibles.Text = $"Places disponibles : {seanceCourante.PlacesDisponibles}/{seanceCourante.PlacesMax}";

            listeParticipants.Clear();
            var participants = await SingletonSeance.getInstance().getParticipantsSeance(idSeance);
            foreach (var p in participants)
                listeParticipants.Add(p);
        }
    }
}
