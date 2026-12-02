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
    public sealed partial class PageStatistiques : Page
    {
        public PageStatistiques()
        {
            InitializeComponent();
            chargerStatistiques();
        }

        private async Task chargerStatistiques()
        {
            var stats = SingletonStatistiques.getInstance();

            txtSeancesMax.Text = await stats.getParticipantPlusSeances();

            foreach (var item in await stats.getPrixMoyenParParticipant())
                lvPrixMoyen.Items.Add(item);

            foreach (var item in await stats.getNotesParActivite())
                lvNotesActivites.Items.Add(item);

            foreach (var item in await stats.getMoyenneNotes())
                lvMoyenneNotes.Items.Add(item);

            foreach (var item in await stats.getParticipantsParActivite())
                lvParticipantsActivites.Items.Add(item);

            foreach (var item in await stats.getParticipantsParMois())
                lvParticipantsMois.Items.Add(item);
        }
    }
}
