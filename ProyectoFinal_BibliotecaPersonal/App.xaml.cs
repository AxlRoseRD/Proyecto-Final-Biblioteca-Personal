using ProyectoFinal_BibliotecaPersonal.Services;
using ProyectoFinal_BibliotecaPersonal.ViewModels;
using ProyectoFinal_BibliotecaPersonal.Views;


namespace ProyectoFinal_BibliotecaPersonal
{
    public partial class App : Application
    {
        private readonly DatabaseService databaseService;
        private readonly StatisticsViewModel statisticsViewModel;
        private readonly SearchViewModel searchViewModel;

        public App(
            DatabaseService databaseService,
            StatisticsViewModel statisticsViewModel,
            SearchViewModel searchViewModel)
        {
            InitializeComponent();

            this.databaseService = databaseService;
            this.statisticsViewModel = statisticsViewModel;
            this.searchViewModel = searchViewModel;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(
                new StartupPage(databaseService, statisticsViewModel, searchViewModel));
        }
    }
}
